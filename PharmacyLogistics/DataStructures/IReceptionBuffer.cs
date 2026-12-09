using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// TDA Buffer de recepción: zona de espera FIFO (primero en llegar, primero en salir) donde se reciben
    /// los elementos antes de procesarlos; por ejemplo, los pedidos antes de entrar a la cola de despacho.
    /// </summary>
    /// <typeparam name="T">Tipo de los elementos; no se admiten nulos.</typeparam>
    public interface IReceptionBuffer<T>
    {
        /// <summary>Número de elementos en espera. Tiempo O(1), espacio O(1).</summary>
        int Count { get; }

        /// <summary>Indica si no hay elementos en espera. Tiempo O(1), espacio O(1).</summary>
        bool IsEmpty { get; }

        /// <summary>Indica si el buffer ya no admite más elementos. Tiempo O(1), espacio O(1).</summary>
        bool IsFull { get; }

        /// <summary>Recibe un elemento al final de la fila. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el elemento es nulo.</exception>
        /// <exception cref="BufferFullException">Si el buffer tiene capacidad fija y está lleno.</exception>
        void Receive(T item);

        /// <summary>Retira el elemento más antiguo. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="EmptyStructureException">Si el buffer está vacío.</exception>
        T TakeNext();

        /// <summary>Intenta retirar el elemento más antiguo. Tiempo O(1), espacio O(1).</summary>
        bool TryTakeNext([MaybeNullWhen(false)] out T item);

        /// <summary>
        /// Indica si caben <paramref name="count"/> elementos más sin superar la capacidad; permite que una
        /// operación que recibe varios elementos sea atómica. Tiempo O(1), espacio O(1).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Si <paramref name="count"/> es negativo.</exception>
        bool CanReceive(int count);

        /// <summary>
        /// Copia los elementos en orden de llegada (FIFO) sin modificar el buffer. Tiempo O(n), espacio O(n).
        /// </summary>
        T[] ToArray();
    }
}
