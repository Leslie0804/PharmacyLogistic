namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Nodo de la red logística: fábrica, almacén o farmacia.
    /// Las coordenadas X/Y ubican el nodo en el plano para dibujar la red.
    /// </summary>
    public sealed class DistributionNode
    {
        public required string Id
        {
            get;
            init => field = DomainRules.RequireText(value, "identificador del nodo");
        }

        public required string Name
        {
            get;
            init => field = DomainRules.RequireText(value, "nombre del nodo");
        }

        public required NodeType NodeType
        {
            get;
            init => field = DomainRules.RequireDefined(value, "tipo de nodo");
        }

        public required string PostalCode
        {
            get;
            init => field = DomainRules.RequirePostalCode(value, "código postal del nodo");
        }

        public required double X
        {
            get;
            init => field = DomainRules.RequireFinite(value, "coordenada X del nodo");
        }

        public required double Y
        {
            get;
            init => field = DomainRules.RequireFinite(value, "coordenada Y del nodo");
        }

        /// <summary>
        /// Devuelve, en el mismo orden, los nodos del tipo indicado. Tiempo O(V), espacio O(V).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el arreglo de nodos es nulo.</exception>
        public static DistributionNode[] SelectByType(DistributionNode[] nodes, NodeType nodeType)
        {
            if (nodes is null)
            {
                throw new ArgumentNullException(nameof(nodes), "Se necesitan los nodos para filtrarlos por tipo.");
            }

            var selected = new DistributionNode[nodes.Length];
            int count = 0;
            foreach (DistributionNode node in nodes)
            {
                if (node.NodeType == nodeType)
                {
                    selected[count++] = node;
                }
            }

            return selected[..count];
        }
    }
}
