using PharmacyLogistics.Domain;

namespace PharmacyLogistics.UI
{
    /// <summary>Datos del clic sobre un nodo del mapa: qué nodo y con qué botón del mouse.</summary>
    public sealed class NodeClickedEventArgs : EventArgs
    {
        /// <summary>Datos del clic: el nodo y el botón del mouse. Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el nodo es nulo.</exception>
        public NodeClickedEventArgs(DistributionNode node, MouseButtons button)
        {
            Node = node ?? throw new ArgumentNullException(nameof(node), "El clic debe indicar el nodo.");
            Button = button;
        }

        public DistributionNode Node { get; }

        public MouseButtons Button { get; }
    }
}
