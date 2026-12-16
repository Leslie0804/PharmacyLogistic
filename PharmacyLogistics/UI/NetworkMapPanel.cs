using System.Drawing.Drawing2D;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.UI
{
    /// <summary>
    /// Panel que dibuja la red logística con GDI+ y doble búfer (sin parpadeo): nodos por tipo, tramos, tramos
    /// cerrados, la ruta calculada y las marcas de la animación de Dijkstra. Avisa los clics sobre nodos y tramos;
    /// no contiene lógica de negocio.
    /// </summary>
    /// <remarks>
    /// Las coordenadas X/Y de los nodos se escalan para que la red quepa en el panel y se recalculan al
    /// redimensionar. Con unos 40 nodos y 70 tramos, las búsquedas lineales del dibujo son instantáneas.
    /// </remarks>
    public sealed class NetworkMapPanel : Panel
    {
        private const float MapMargin = 30f;
        private const float LegendHeight = 40f;
        private const int LegendColumns = 3;
        private const float LegendColumnWidth = 175f;
        private const float RoadHitTolerance = 6f;

        private static readonly LegendEntry[] Legend =
        [
            new(Color.DarkRed, "Fábrica"),
            new(Color.DarkOrange, "Almacén"),
            new(Color.SeaGreen, "Farmacia"),
            new(Color.RoyalBlue, "Ruta calculada"),
            new(Color.MediumPurple, "Distancia fija (animación)"),
            new(Color.Red, "Tramo cerrado")
        ];

        private readonly Font labelFont = new("Segoe UI", 7f);
        private readonly Font legendFont = new("Segoe UI", 8f);
        private DistributionNode[] nodes = [];
        private RoadEdge[] roads = [];
        private int[] roadFromIndex = [];
        private int[] roadToIndex = [];
        private bool[] isRoadClosed = [];
        private bool[] isRoadOnRoute = [];
        private bool[] isNodeOnRoute = [];
        private Color?[] packageRoadColors = [];
        private Color?[] packageNodeColors = [];
        private bool[] isNodeSettled = [];
        private int originIndex = -1;
        private int destinationIndex = -1;
        private int currentIndex = -1;
        private int selectedRoadIndex = -1;
        private int relaxingRoadIndex = -1;
        private double minX;
        private double minY;
        private double scale = 1;
        private float offsetX;
        private float offsetY;

        /// <summary>Crea el mapa vacío con doble búfer (sin parpadeo); la red se carga con ShowNetwork.</summary>
        public NetworkMapPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        /// <summary>Se produce al hacer clic sobre un nodo (con cualquier botón).</summary>
        public event EventHandler<NodeClickedEventArgs>? NodeClicked;

        /// <summary>Se produce al hacer clic cerca de un tramo que no está debajo de un nodo.</summary>
        public event EventHandler<RoadClickedEventArgs>? RoadClicked;

        /// <summary>Carga la red a dibujar y borra cualquier marca anterior. Tiempo O(V·E), espacio O(V + E).</summary>
        public void ShowNetwork(DistributionNode[] networkNodes, RoadEdge[] networkRoads)
        {
            nodes = (DistributionNode[])RequireValue(networkNodes, nameof(networkNodes)).Clone();
            roads = (RoadEdge[])RequireValue(networkRoads, nameof(networkRoads)).Clone();
            roadFromIndex = new int[roads.Length];
            roadToIndex = new int[roads.Length];
            for (int road = 0; road < roads.Length; road++)
            {
                roadFromIndex[road] = IndexOfNode(roads[road].From.Id);
                roadToIndex[road] = IndexOfNode(roads[road].To.Id);
            }

            isRoadClosed = new bool[roads.Length];
            isRoadOnRoute = new bool[roads.Length];
            isNodeOnRoute = new bool[nodes.Length];
            packageRoadColors = new Color?[roads.Length];
            packageNodeColors = new Color?[nodes.Length];
            isNodeSettled = new bool[nodes.Length];
            UpdateLayout();
            Invalidate();
        }

        /// <summary>Marca como cerrados exactamente los tramos indicados. Tiempo O(E·c).</summary>
        public void ShowClosedRoads(RoadEdge[] closedRoads)
        {
            Array.Clear(isRoadClosed);
            foreach (RoadEdge closed in RequireValue(closedRoads, nameof(closedRoads)))
            {
                int index = Array.IndexOf(roads, closed);
                if (index >= 0)
                {
                    isRoadClosed[index] = true;
                }
            }

            Invalidate();
        }

        /// <summary>Resalta una ruta (vacía = ninguna) y marca su origen y destino. Tiempo O(L·E).</summary>
        public void ShowRoute(DistributionNode[] routeNodes)
        {
            RequireValue(routeNodes, nameof(routeNodes));
            Array.Clear(isRoadOnRoute);
            Array.Clear(isNodeOnRoute);
            for (int position = 0; position < routeNodes.Length; position++)
            {
                MarkRouteNode(routeNodes, position);
            }

            Invalidate();
        }

        /// <summary>Resalta en un color propio la ruta de un paquete seleccionado.</summary>
        public void ShowPackageRoute(DistributionNode[] routeNodes, Color color)
        {
            Array.Clear(packageRoadColors);
            Array.Clear(packageNodeColors);
            for (int i = 0; i < routeNodes.Length; i++)
            {
                int node = IndexOfNode(routeNodes[i].Id);
                if (node >= 0) packageNodeColors[node] = color;
                if (i + 1 < routeNodes.Length)
                {
                    int road = IndexOfRoad(node, IndexOfNode(routeNodes[i + 1].Id));
                    if (road >= 0) packageRoadColors[road] = color;
                }
            }
            Invalidate();
        }

        /// <summary>Marca el origen y el destino elegidos (también cuando no hay ruta). Tiempo O(V).</summary>
        public void ShowEndpoints(DistributionNode origin, DistributionNode destination)
        {
            originIndex = IndexOfNode(RequireValue(origin, nameof(origin)).Id);
            destinationIndex = IndexOfNode(RequireValue(destination, nameof(destination)).Id);
            Invalidate();
        }

        /// <summary>Resalta el tramo seleccionado para cerrarlo. Tiempo O(E).</summary>
        public void SelectRoad(RoadEdge road)
        {
            selectedRoadIndex = Array.IndexOf(roads, RequireValue(road, nameof(road)));
            Invalidate();
        }

        /// <summary>Quita el resaltado del tramo seleccionado. Tiempo O(1).</summary>
        public void ClearRoadSelection()
        {
            selectedRoadIndex = -1;
            Invalidate();
        }

        /// <summary>Quita las marcas de la animación de Dijkstra. Tiempo O(V).</summary>
        public void ClearTraceMarks()
        {
            Array.Clear(isNodeSettled);
            currentIndex = -1;
            relaxingRoadIndex = -1;
            Invalidate();
        }

        /// <summary>Marca un nodo cuya distancia ya es definitiva y lo deja como nodo actual. Tiempo O(V).</summary>
        public void MarkSettled(string nodeId)
        {
            MarkCurrent(nodeId);
            if (currentIndex >= 0)
            {
                isNodeSettled[currentIndex] = true;
            }
        }

        /// <summary>Marca el nodo que Dijkstra está procesando y quita el tramo en relajación. Tiempo O(V).</summary>
        public void MarkCurrent(string nodeId)
        {
            currentIndex = IndexOfNode(RequireValue(nodeId, nameof(nodeId)));
            relaxingRoadIndex = -1;
            Invalidate();
        }

        /// <summary>Resalta el tramo que se está relajando. Tiempo O(V + E).</summary>
        public void MarkRelaxation(string fromId, string toId)
        {
            currentIndex = IndexOfNode(RequireValue(fromId, nameof(fromId)));
            relaxingRoadIndex = IndexOfRoad(currentIndex, IndexOfNode(RequireValue(toId, nameof(toId))));
            Invalidate();
        }

        // Los métodos públicos no aceptan nulos: el nombre del parámetro en la excepción indica cuál faltó.
        private static T RequireValue<T>(T? value, string parameterName)
            where T : class
        {
            return value ?? throw new ArgumentNullException(parameterName, "El mapa de la red no admite datos nulos.");
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateLayout();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int node = FindNodeAt(e.Location);
            if (node >= 0)
            {
                NodeClicked?.Invoke(this, new NodeClickedEventArgs(nodes[node], e.Button));
                return;
            }

            int road = FindRoadAt(e.Location);
            if (road >= 0)
            {
                RoadClicked?.Invoke(this, new RoadClickedEventArgs(roads[road]));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (nodes.Length == 0)
            {
                TextRenderer.DrawText(graphics, "Sin red cargada", Font, ClientRectangle, Color.Gray);
                return;
            }

            DrawRoads(graphics);
            DrawNodes(graphics);
            DrawLegend(graphics);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                labelFont.Dispose();
                legendFont.Dispose();
            }

            base.Dispose(disposing);
        }

        // ================= Dibujo =================

        private void DrawRoads(Graphics graphics)
        {
            for (int road = 0; road < roads.Length; road++)
            {
                using Pen pen = CreateRoadPen(road);
                graphics.DrawLine(pen, ToScreen(roadFromIndex[road]), ToScreen(roadToIndex[road]));
            }

            for (int road = 0; road < roads.Length; road++)
            {
                if (isRoadOnRoute[road] || packageRoadColors[road].HasValue || road == selectedRoadIndex)
                {
                    DrawRoadLabel(graphics, road);
                }
            }
        }

        // El orden de los casos define qué marca gana si un tramo tiene varias.
        private Pen CreateRoadPen(int road)
        {
            if (road == relaxingRoadIndex)
            {
                return new Pen(Color.Gold, 4f);
            }

            if (road == selectedRoadIndex)
            {
                return new Pen(Color.Magenta, 4f) { DashStyle = isRoadClosed[road] ? DashStyle.Dash : DashStyle.Solid };
            }

            if (isRoadClosed[road])
            {
                return new Pen(Color.Red, 2f) { DashStyle = DashStyle.Dash };
            }

            if (packageRoadColors[road] is Color packageColor)
            {
                return new Pen(packageColor, 5f);
            }

            return isRoadOnRoute[road] ? new Pen(Color.RoyalBlue, 4f) : new Pen(Color.LightGray, 1.5f);
        }

        private void DrawRoadLabel(Graphics graphics, int road)
        {
            PointF from = ToScreen(roadFromIndex[road]);
            PointF to = ToScreen(roadToIndex[road]);
            var middle = new PointF((from.X + to.X) / 2, (from.Y + to.Y) / 2);
            string text = $"{roads[road].DistanceKm:0.0} km";
            SizeF size = graphics.MeasureString(text, labelFont);
            var box = new RectangleF(middle.X - size.Width / 2, middle.Y - size.Height / 2, size.Width, size.Height);
            graphics.FillRectangle(Brushes.White, box);
            graphics.DrawString(text, labelFont, Brushes.Navy, box.Location);
        }

        private void DrawNodes(Graphics graphics)
        {
            for (int node = 0; node < nodes.Length; node++)
            {
                PointF center = ToScreen(node);
                float radius = RadiusOf(nodes[node].NodeType);
                var circle = new RectangleF(center.X - radius, center.Y - radius, radius * 2, radius * 2);
                using (var brush = new SolidBrush(FillColorOf(node)))
                {
                    graphics.FillEllipse(brush, circle);
                }

                DrawNodeRing(graphics, node, circle);
                var labelPosition = new PointF(center.X + radius, center.Y - radius - 9);
                graphics.DrawString(nodes[node].Id, labelFont, Brushes.DimGray, labelPosition);
            }
        }

        private void DrawNodeRing(Graphics graphics, int node, RectangleF circle)
        {
            if (node == currentIndex)
            {
                using var currentPen = new Pen(Color.Gold, 4f);
                graphics.DrawEllipse(currentPen, RectangleF.Inflate(circle, 3, 3));
            }

            if (packageNodeColors[node] is Color packageColor)
            {
                using var packagePen = new Pen(packageColor, 3f);
                graphics.DrawEllipse(packagePen, RectangleF.Inflate(circle, 4, 4));
            }

            if (node == originIndex || node == destinationIndex)
            {
                using var endpointPen = new Pen(Color.Black, 2.5f);
                graphics.DrawEllipse(endpointPen, RectangleF.Inflate(circle, 2, 2));
                string label = node == originIndex ? "ORIGEN" : "DESTINO";
                graphics.DrawString(label, labelFont, Brushes.Black, circle.Left, circle.Bottom + 1);
            }
        }

        private Color FillColorOf(int node)
        {
            if (isNodeSettled[node])
            {
                return Color.MediumPurple;
            }

            if (isNodeOnRoute[node])
            {
                return Color.RoyalBlue;
            }

            return nodes[node].NodeType switch
            {
                NodeType.Factory => Color.DarkRed,
                NodeType.Warehouse => Color.DarkOrange,
                _ => Color.SeaGreen
            };
        }

        private static float RadiusOf(NodeType nodeType) => nodeType switch
        {
            NodeType.Factory => 9f,
            NodeType.Warehouse => 7f,
            _ => 4.5f
        };

        // La leyenda ocupa una franja reservada abajo (UpdateLayout no pone nodos ahí), así no tapa la red.
        private void DrawLegend(Graphics graphics)
        {
            float stripTop = ClientSize.Height - LegendHeight;
            graphics.DrawLine(Pens.Gainsboro, 0, stripTop, ClientSize.Width, stripTop);
            for (int entry = 0; entry < Legend.Length; entry++)
            {
                float left = 8 + entry % LegendColumns * LegendColumnWidth;
                float top = stripTop + 4 + entry / LegendColumns * 17;
                using var brush = new SolidBrush(Legend[entry].Color);
                graphics.FillEllipse(brush, left, top + 3, 9, 9);
                graphics.DrawString(Legend[entry].Text, legendFont, Brushes.Black, left + 13, top);
            }
        }

        // ================= Escala y selección con el mouse =================

        private void UpdateLayout()
        {
            if (nodes.Length == 0)
            {
                return;
            }

            (minX, minY, double maxX, double maxY) = FindBounds();
            double spanX = Math.Max(1, maxX - minX);
            double spanY = Math.Max(1, maxY - minY);
            double usableWidth = Math.Max(1, ClientSize.Width - 2 * MapMargin);
            double mapHeight = ClientSize.Height - LegendHeight;
            double usableHeight = Math.Max(1, mapHeight - 2 * MapMargin);
            scale = Math.Min(usableWidth / spanX, usableHeight / spanY);
            offsetX = (float)((ClientSize.Width - spanX * scale) / 2);
            offsetY = (float)((mapHeight - spanY * scale) / 2);
            Invalidate();
        }

        private (double MinX, double MinY, double MaxX, double MaxY) FindBounds()
        {
            double lowX = nodes[0].X, lowY = nodes[0].Y, highX = nodes[0].X, highY = nodes[0].Y;
            foreach (DistributionNode node in nodes)
            {
                lowX = Math.Min(lowX, node.X);
                lowY = Math.Min(lowY, node.Y);
                highX = Math.Max(highX, node.X);
                highY = Math.Max(highY, node.Y);
            }

            return (lowX, lowY, highX, highY);
        }

        private PointF ToScreen(int node) => new(
            offsetX + (float)((nodes[node].X - minX) * scale),
            offsetY + (float)((nodes[node].Y - minY) * scale));

        private int FindNodeAt(Point location)
        {
            for (int node = 0; node < nodes.Length; node++)
            {
                PointF center = ToScreen(node);
                double distance = Math.Sqrt(Square(location.X - center.X) + Square(location.Y - center.Y));
                if (distance <= RadiusOf(nodes[node].NodeType) + 3)
                {
                    return node;
                }
            }

            return -1;
        }

        // Devuelve el tramo más cercano al clic, si está a menos de la tolerancia.
        private int FindRoadAt(Point location)
        {
            int nearest = -1;
            double nearestDistance = RoadHitTolerance;
            for (int road = 0; road < roads.Length; road++)
            {
                PointF start = ToScreen(roadFromIndex[road]);
                double distance = DistanceToSegment(location, start, ToScreen(roadToIndex[road]));
                if (distance <= nearestDistance)
                {
                    nearest = road;
                    nearestDistance = distance;
                }
            }

            return nearest;
        }

        // Proyección del punto sobre el segmento, limitada a sus extremos (t entre 0 y 1).
        private static double DistanceToSegment(Point point, PointF start, PointF end)
        {
            double deltaX = end.X - start.X;
            double deltaY = end.Y - start.Y;
            double lengthSquared = Square(deltaX) + Square(deltaY);
            double t = lengthSquared == 0
                ? 0
                : Math.Clamp(((point.X - start.X) * deltaX + (point.Y - start.Y) * deltaY) / lengthSquared, 0, 1);
            double closestX = start.X + t * deltaX;
            double closestY = start.Y + t * deltaY;
            return Math.Sqrt(Square(point.X - closestX) + Square(point.Y - closestY));
        }

        private static double Square(double value) => value * value;

        private void MarkRouteNode(DistributionNode[] routeNodes, int position)
        {
            int node = IndexOfNode(routeNodes[position].Id);
            if (node < 0)
            {
                return;
            }

            isNodeOnRoute[node] = true;
            int road = position > 0 ? IndexOfRoad(IndexOfNode(routeNodes[position - 1].Id), node) : -1;
            if (road >= 0)
            {
                isRoadOnRoute[road] = true;
            }
        }

        private int IndexOfNode(string nodeId)
        {
            for (int node = 0; node < nodes.Length; node++)
            {
                if (nodes[node].Id == nodeId)
                {
                    return node;
                }
            }

            return -1;
        }

        // Busca el tramo sin importar el sentido (la red es no dirigida).
        private int IndexOfRoad(int firstNode, int secondNode)
        {
            for (int road = 0; road < roads.Length; road++)
            {
                bool sameDirection = roadFromIndex[road] == firstNode && roadToIndex[road] == secondNode;
                bool oppositeDirection = roadFromIndex[road] == secondNode && roadToIndex[road] == firstNode;
                if (sameDirection || oppositeDirection)
                {
                    return road;
                }
            }

            return -1;
        }

        private readonly record struct LegendEntry(Color Color, string Text);
    }
}
