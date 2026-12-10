using System.Diagnostics;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Sube la prioridad del proceso y del hilo mientras un benchmark mide, y la restaura al terminar (aunque se
    /// cancele o falle), usándose con <c>using</c>. En un procesador híbrido (núcleos de rendimiento y de eficiencia),
    /// Windows tiende a dejar los hilos de mayor prioridad en los núcleos rápidos; sin esto, un hilo que cambió de
    /// núcleo a mitad de la medición llegó a tardar el triple.
    /// </summary>
    internal sealed class MeasurementPriority : IDisposable
    {
        private readonly Process process = Process.GetCurrentProcess();
        private readonly ProcessPriorityClass previousProcessPriority;
        private readonly ThreadPriority previousThreadPriority = Thread.CurrentThread.Priority;

        private MeasurementPriority()
        {
            previousProcessPriority = process.PriorityClass;
            process.PriorityClass = ProcessPriorityClass.High;
            Thread.CurrentThread.Priority = ThreadPriority.Highest;
        }

        /// <summary>Sube la prioridad; al liberar el objeto devuelto se restaura la anterior. Tiempo O(1).</summary>
        public static MeasurementPriority Raise() => new();

        /// <summary>Restaura las prioridades anteriores del hilo y del proceso. Tiempo O(1).</summary>
        public void Dispose()
        {
            Thread.CurrentThread.Priority = previousThreadPriority;
            process.PriorityClass = previousProcessPriority;
            process.Dispose();
        }
    }
}
