using System.Diagnostics.CodeAnalysis;

namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// TDA Pila (último en entrar, primero en salir). Implementación prevista: pila enlazada (Fase 3).
    /// </summary>
    /// <typeparam name="T">Tipo de los elementos; no se admiten nulos.</typeparam>
    public interface IStack<T>
    {
        /// <summary>Número de elementos. Tiempo O(1), espacio O(1).</summary>
        int Count { get; }

        /// <summary>Indica si la pila no tiene elementos. Tiempo O(1), espacio O(1).</summary>
        bool IsEmpty { get; }

        /// <summary>Coloca un elemento en la cima. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el elemento es nulo.</exception>
        void Push(T item);

        /// <summary>Retira y devuelve el elemento de la cima. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="EmptyStructureException">Si la pila está vacía.</exception>
        T Pop();

        /// <summary>Intenta retirar el elemento de la cima. Tiempo O(1), espacio O(1).</summary>
        bool TryPop([MaybeNullWhen(false)] out T item);

        /// <summary>Consulta, sin retirarlo, el elemento de la cima. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="EmptyStructureException">Si la pila está vacía.</exception>
        T Peek();

        /// <summary>Copia los elementos de la cima al fondo sin modificar la pila. Tiempo O(n), espacio O(n).</summary>
        T[] ToArray();
    }
}
