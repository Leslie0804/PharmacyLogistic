using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// TDA Cola de prioridad: siempre entrega primero el elemento de mayor prioridad según un
    /// <see cref="IComparer{T}"/> que recibe la implementación. Implementación prevista: heap binario (Fase 3).
    /// </summary>
    /// <typeparam name="T">Tipo de los elementos; no se admiten nulos.</typeparam>
    public interface IPriorityQueue<T>
    {
        /// <summary>Número de elementos. Tiempo O(1), espacio O(1).</summary>
        int Count { get; }

        /// <summary>Indica si la cola no tiene elementos. Tiempo O(1), espacio O(1).</summary>
        bool IsEmpty { get; }

        /// <summary>Inserta un elemento. Tiempo O(log n), espacio O(1) amortizado.</summary>
        /// <exception cref="ArgumentNullException">Si el elemento es nulo.</exception>
        void Enqueue(T item);

        /// <summary>Extrae el elemento de mayor prioridad. Tiempo O(log n), espacio O(1).</summary>
        /// <exception cref="EmptyStructureException">Si la cola está vacía.</exception>
        T Dequeue();

        /// <summary>Intenta extraer el elemento de mayor prioridad. Tiempo O(log n), espacio O(1).</summary>
        bool TryDequeue([MaybeNullWhen(false)] out T item);

        /// <summary>Consulta, sin extraerlo, el elemento de mayor prioridad. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="EmptyStructureException">Si la cola está vacía.</exception>
        T Peek();

        /// <summary>
        /// Intenta eliminar un elemento cualquiera de la cola (no solo el de mayor prioridad).
        /// Tiempo O(n) por la búsqueda lineal más O(log n) para reacomodar; espacio O(1).
        /// </summary>
        /// <returns><c>true</c> si se eliminó; <c>false</c> si no estaba.</returns>
        bool TryRemove(T item);

        /// <summary>
        /// Copia los elementos en orden de prioridad (el primero es el que saldría primero) sin modificar la cola.
        /// Tiempo O(n log n), espacio O(n).
        /// </summary>
        T[] ToArray();
    }
}
