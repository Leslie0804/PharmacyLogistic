using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Tests.Services
{
    /// <summary>
    /// Etiqueta las componentes conexas con unión-búsqueda sobre arreglos simples; la usan las pruebas
    /// para comprobar, de forma independiente al código de producción, que la red es conexa.
    /// </summary>
    internal static class ConnectedComponents
    {
        public static int[] Label(DistributionNode[] nodes, RoadEdge[] edges)
        {
            int[] parent = CreateSingletons(nodes.Length);
            foreach (RoadEdge edge in edges)
            {
                int first = FindRoot(parent, IndexOf(nodes, edge.From));
                int second = FindRoot(parent, IndexOf(nodes, edge.To));
                parent[first] = second;
            }

            int[] labels = new int[nodes.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = FindRoot(parent, i);
            }

            return labels;
        }

        // Al inicio cada nodo es su propia componente (su propio padre).
        private static int[] CreateSingletons(int count)
        {
            int[] parent = new int[count];
            for (int i = 0; i < count; i++)
            {
                parent[i] = i;
            }

            return parent;
        }

        private static int FindRoot(int[] parent, int index)
        {
            while (parent[index] != index)
            {
                index = parent[index];
            }

            return index;
        }

        private static int IndexOf(DistributionNode[] nodes, DistributionNode node)
        {
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i].Id == node.Id)
                {
                    return i;
                }
            }

            throw new InvalidOperationException($"El nodo {node.Id} no pertenece a la red.");
        }
    }
}
