namespace PharmacyLogistics.Services
{
    /// <summary>Estructuras que compara el benchmark de búsqueda.</summary>
    public enum SearchStructureKind
    {
        /// <summary>Tabla hash con encadenamiento: O(1) promedio.</summary>
        HashTable = 0,

        /// <summary>Árbol binario de búsqueda: O(log n) promedio con inserción aleatoria.</summary>
        BinarySearchTree = 1,

        /// <summary>Recorrido secuencial de un arreglo: O(n).</summary>
        Sequential = 2
    }
}
