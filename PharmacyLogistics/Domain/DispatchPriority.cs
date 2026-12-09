namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Prioridad de despacho de un pedido. Un valor numérico mayor significa mayor prioridad:
    /// Express → Controlado → Refrigerado → Estándar. A igual prioridad se despacha primero el más antiguo.
    /// </summary>
    /// <remarks>
    /// No se captura: se calcula a partir del nivel de servicio y del contenido del pedido
    /// (ver <see cref="Order.DispatchPriority"/>). Criterio documentado en docs/fase-2-arquitectura-y-tdas.md.
    /// </remarks>
    public enum DispatchPriority
    {
        Standard = 0,
        Refrigerated = 1,
        Controlled = 2,
        Express = 3
    }
}
