using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Genera pedidos de las farmacias de la red, con 1 a 4 medicamentos distintos, y un paquete con número de
    /// guía único por pedido.
    /// </summary>
    public sealed class PharmacyOrderGenerator
    {
        public const int OrderCount = 80;
        public const string TrackingPrefix = "PL-";

        // [SUPUESTO] Proporción de pedidos con servicio Express.
        private const double ExpressProbability = 0.30;
        private const int MaxLinesPerOrder = 4;
        private const int MaxQuantityPerLine = 5;

        private readonly Random random;

        /// <summary>Crea el generador con la fuente aleatoria del escenario (semilla fija). Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la fuente aleatoria es nula.</exception>
        public PharmacyOrderGenerator(Random random)
        {
            this.random = random ?? throw new ArgumentNullException(
                nameof(random), "El generador de pedidos necesita una fuente de números aleatorios.");
        }

        /// <summary>Formato de un número de guía: PL- seguido de 6 dígitos. Tiempo O(1), espacio O(1).</summary>
        public static string FormatTrackingNumber(int number) => $"{TrackingPrefix}{number:000000}";

        /// <summary>
        /// Crea 80 pedidos con orden de llegada 1..80, cada uno de una farmacia elegida al azar.
        /// Tiempo O(p), espacio O(p).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si las farmacias o el catálogo son nulos.</exception>
        /// <exception cref="ArgumentException">Si no hay farmacias o el catálogo está vacío.</exception>
        public Order[] CreateOrders(DistributionNode[] pharmacies, Medicine[] catalog)
        {
            RequireNotEmpty(pharmacies, nameof(pharmacies));
            RequireNotEmpty(catalog, nameof(catalog));
            var orders = new Order[OrderCount];
            for (int index = 0; index < OrderCount; index++)
            {
                orders[index] = CreateOrder(index, pharmacies);
                AddLines(orders[index], catalog);
            }

            return orders;
        }

        /// <summary>Crea un paquete por pedido con guías PL-000001, PL-000002, … Tiempo O(p), espacio O(p).</summary>
        /// <exception cref="ArgumentNullException">Si los pedidos son nulos.</exception>
        public static Package[] CreatePackages(Order[] orders)
        {
            RequireArray(orders, nameof(orders));
            var packages = new Package[orders.Length];
            for (int index = 0; index < orders.Length; index++)
            {
                packages[index] = new Package(FormatTrackingNumber(index + 1), orders[index]);
            }

            return packages;
        }

        private static void RequireArray<T>(T[] values, string parameterName)
        {
            if (values is null)
            {
                throw new ArgumentNullException(parameterName, "El generador de pedidos no admite arreglos nulos.");
            }
        }

        private static void RequireNotEmpty<T>(T[] values, string parameterName)
        {
            RequireArray(values, parameterName);
            if (values.Length == 0)
            {
                throw new ArgumentException("El generador de pedidos necesita al menos un elemento.", parameterName);
            }
        }

        private Order CreateOrder(int index, DistributionNode[] pharmacies)
        {
            return new Order
            {
                Id = $"PED-{index + 1:0000}",
                Pharmacy = pharmacies[random.Next(pharmacies.Length)],
                ServiceLevel = NextServiceLevel(),
                ArrivalSequence = index + 1
            };
        }

        private ServiceLevel NextServiceLevel()
        {
            return random.NextDouble() < ExpressProbability ? ServiceLevel.Express : ServiceLevel.Standard;
        }

        private void AddLines(Order order, Medicine[] catalog)
        {
            int lineCount = random.Next(1, MaxLinesPerOrder + 1);
            while (order.LineCount < lineCount)
            {
                Medicine medicine = catalog[random.Next(catalog.Length)];
                if (!ContainsMedicine(order, medicine))
                {
                    order.AddLine(new OrderLine(medicine, random.Next(1, MaxQuantityPerLine + 1)));
                }
            }
        }

        private static bool ContainsMedicine(Order order, Medicine medicine)
        {
            foreach (OrderLine line in order.GetLines())
            {
                if (ReferenceEquals(line.Medicine, medicine))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
