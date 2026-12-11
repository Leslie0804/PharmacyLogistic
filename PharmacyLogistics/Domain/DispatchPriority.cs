namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Prioridad de despacho de un pedido. Express antecede a Estándar; a igual prioridad se despacha primero el más antiguo.
    /// </summary>
    /// <remarks>
    /// Solo existen los dos niveles que se muestran en la cola. Un pedido con medicamento refrigerado se promueve
    /// automáticamente a Express (ver <see cref="Order.DispatchPriority"/>).
    /// </remarks>
    public enum DispatchPriority
    {
        Standard = 0,
        Express = 1
    }
}
