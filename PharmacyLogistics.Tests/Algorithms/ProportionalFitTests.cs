using PharmacyLogistics.Algorithms;

namespace PharmacyLogistics.Tests.Algorithms
{
    public class ProportionalFitTests
    {
        [Fact]
        public void ExactlyProportionalPoints_RecoverTheConstant()
        {
            Assert.Equal(2.0, ProportionalFit.FitConstant([1, 2, 3], [2, 4, 6]), 12);
        }

        // c = Σ f·y / Σ f² = (1·1 + 2·3) / (1² + 2²) = 7 / 5 = 1.4: ni 1 (primer punto) ni 1.5 (segundo punto).
        [Fact]
        public void NoisyPoints_GiveTheLeastSquaresConstant()
        {
            Assert.Equal(1.4, ProportionalFit.FitConstant([1, 2], [1, 3]), 12);
        }

        // Con los tres tamaños del benchmark, la c ajustada minimiza el error: moverla en cualquier sentido lo sube.
        [Fact]
        public void FittedConstant_MinimizesTheSquaredError()
        {
            double[] theoretical = [132_877, 780_482, 1_660_964];
            double[] measured = [0.97, 5.52, 12.89];

            double constant = ProportionalFit.FitConstant(theoretical, measured);

            double best = SquaredError(theoretical, measured, constant);
            Assert.True(best < SquaredError(theoretical, measured, constant * 1.01));
            Assert.True(best < SquaredError(theoretical, measured, constant * 0.99));
        }

        [Fact]
        public void InvalidPoints_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => ProportionalFit.FitConstant(null!, [1]));
            Assert.Throws<ArgumentNullException>(() => ProportionalFit.FitConstant([1], null!));
            Assert.Throws<ArgumentException>(() => ProportionalFit.FitConstant([], []));
            Assert.Throws<ArgumentException>(() => ProportionalFit.FitConstant([1, 2], [1]));
            var allZero = Assert.Throws<ArgumentException>(() => ProportionalFit.FitConstant([0, 0], [1, 2]));
            Assert.Contains("cero", allZero.Message);
        }

        private static double SquaredError(double[] theoretical, double[] measured, double constant)
        {
            double total = 0;
            for (int i = 0; i < theoretical.Length; i++)
            {
                double difference = measured[i] - (constant * theoretical[i]);
                total += difference * difference;
            }

            return total;
        }
    }
}
