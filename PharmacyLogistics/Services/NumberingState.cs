namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Contadores de numeración del despacho (siguiente pedido, siguiente llegada y siguiente guía) en un momento
    /// dado. Revertir un registro o una importación regresa los contadores a este estado: por el invariante LIFO
    /// de la bitácora, así no quedan huecos en la numeración.
    /// </summary>
    internal readonly record struct NumberingState(
        int NextOrderNumber, long NextArrivalSequence, int NextTrackingNumber);
}
