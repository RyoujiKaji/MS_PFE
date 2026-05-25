using System;

namespace Lb8
{
    /// <summary>
    /// Генератор случайных чисел с распределением F(z) = (ln z)^2
    /// </summary>
    public class RandomGenerator
    {
        private readonly Random random;

        // Параметры распределения
        public const double LowerBound = 1.0;      // нижняя граница a
        public const double UpperBound = Math.E;    // верхняя граница b

        // Теоретические характеристики
        public static readonly double ExactMean = 2.0;
        public static readonly double ExactVariance = (Math.E * Math.E + 1) / 2 - 4;

        public RandomGenerator()
        {
            random = new Random();
        }

        public RandomGenerator(int seed)
        {
            random = new Random(seed);
        }

        /// <summary>
        /// Генерация одного случайного числа
        /// </summary>
        public double Generate()
        {
            double xi = random.NextDouble(); // равномерное распределение [0,1)
            return Math.Exp(Math.Sqrt(xi));  // моделирующее соотношение
        }

        public double GenerateNoise(double maxRelativeError)
        {
            double u1 = random.NextDouble();
            double u2 = random.NextDouble();
            double normal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
            return normal * maxRelativeError / 3.0;
        }

        /// <summary>
        /// Генерация выборки заданного размера
        /// </summary>
        public double[] GenerateSample(int size)
        {
            double[] sample = new double[size];
            for (int i = 0; i < size; i++)
            {
                sample[i] = Generate();
            }
            return sample;
        }

        /// <summary>
        /// Функция распределения F(z)
        /// </summary>
        public static double DistributionFunction(double z)
        {
            if (z <= LowerBound) return 0;
            if (z >= UpperBound) return 1;
            double ln = Math.Log(z);
            return ln * ln;
        }

        /// <summary>
        /// Плотность распределения f(z)
        /// </summary>
        public static double ProbabilityDensity(double z)
        {
            if (z < LowerBound || z > UpperBound) return 0;
            return 2 * Math.Log(z) / z;
        }
    }
}