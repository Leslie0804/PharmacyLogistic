namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Ordena paquetes del más urgente al menos urgente con la misma prioridad del despacho (RN-08):
    /// Express → Controlado → Refrigerado → Estándar. A igual urgencia va primero el más pesado y, al final, el de
    /// menor número de guía.
    /// </summary>
    public sealed class PackageUrgencyComparer : PackageComparer
    {
        // Los dos criterios se invierten (second contra first) porque aquí "va antes" significa MAYOR urgencia y
        // MAYOR peso, mientras que el ordenamiento coloca primero lo que el comparador considera menor.
        protected override int CompareByCriterion(Package first, Package second)
        {
            int byUrgency = second.Urgency.CompareTo(first.Urgency);
            return byUrgency != 0 ? byUrgency : second.WeightKg.CompareTo(first.WeightKg);
        }
    }
}
