namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Operación ya realizada que se guarda en la bitácora de auditoría (pila) y sabe deshacerse
    /// (patrón Command). La pila garantiza que se deshace siempre la más reciente primero.
    /// </summary>
    public interface IReversibleOperation
    {
        /// <summary>Descripción en español para mostrar en la bitácora.</summary>
        string Description { get; }

        /// <summary>
        /// Deshace la operación. Debe ser atómica: si no puede completarse, lanza una excepción y no cambia nada.
        /// </summary>
        /// <exception cref="DispatchException">Si la operación ya no puede deshacerse.</exception>
        void Undo();
    }
}
