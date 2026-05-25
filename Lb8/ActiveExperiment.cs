using System.Text;

namespace Lb8
{
    public class ExperimentRun
    {
        public int OriginalOrder { get; set; }
        public int RandomOrder { get; set; }
        public double X1 { get; set; }
        public double X2 { get; set; }
        public double X3 { get; set; }
        public double P_value { get; set; }
        public double A_value { get; set; }
        public double M_value { get; set; }
        public double X2_mean { get; set; }
        public double X2_variance { get; set; }
        public List<double> X2_parallel { get; set; }

        public ExperimentRun()
        {
            X2_parallel = new List<double>();
        }
    }

    public class ActiveExperiment
    {
        private readonly RandomGenerator rng;
        private readonly Model model;
        private readonly RungeKuttaSolver solver;
        private readonly double variationRange = 0.30;
        private readonly int parallelCount;
        private readonly double stepH = 0.01;
        private readonly double simulationTime = ModelConstants.T;
        private readonly double[] initialConditions = new double[5] { 0, 0, 0, 0, 0 };

        // Делегат для логирования
        private Action<string, Color> logger;

        public ActiveExperiment(int parallelCount)
        {
            this.parallelCount = parallelCount;
            rng = new RandomGenerator(Guid.NewGuid().GetHashCode());
            model = new Model();
            solver = new RungeKuttaSolver(5);
        }

        public void SetLogger(Action<string, Color> logAction)
        {
            logger = logAction;
        }

        private void Log(string message, Color color)
        {
            logger?.Invoke(message, color);
        }

        private double GetNaturalValue(double nominal, double codedValue)
        {
            return nominal * (1 + codedValue * variationRange);
        }

        private double RunSingleExperiment(double p, double a, double m, double u)
        {
            model.SetParameters(p, a, m, u);

            double[] currentState = (double[])initialConditions.Clone();
            double t = 0;
            double area = 0;  // Площадь криволинейной трапеции

            while (t < simulationTime)
            {
                double currentH = (t + stepH > simulationTime) ? (simulationTime - t) : stepH;
                double x2_before = currentState[2];
                currentState = solver.NextState(model.ModelEquations, t, currentState, currentH);
                double x2_after = currentState[2];
                area += Math.Abs((x2_before + x2_after) / 2.0) * currentH;

                t += currentH;
            }

            return area;
        }

        private ExperimentRun RunExperimentWithParallel(int order, double x1, double x2, double x3)
        {
            var run = new ExperimentRun
            {
                OriginalOrder = order,
                X1 = x1,
                X2 = x2,
                X3 = x3,
                P_value = GetNaturalValue(ModelConstants.P, x1),
                A_value = GetNaturalValue(ModelConstants.A, x2),
                M_value = GetNaturalValue(ModelConstants.M, x3)
            };

            List<double> results = new List<double>();

            for (int i = 0; i < parallelCount; i++)
            {
                // варьирование факторов
                double p_current = run.P_value;
                double a_current = run.A_value;
                double m_current = run.M_value;

                // добавляем шум 
                double u_current = ModelConstants.U * (1 + rng.GenerateNoise(variationRange));

                double area = RunSingleExperiment(p_current, a_current, m_current, u_current);
                results.Add(area);
            }

            run.X2_parallel = results;
            run.X2_mean = results.Average();
            run.X2_variance = results.Select(v => Math.Pow(v - run.X2_mean, 2)).Average();

            return run;
        }

        public List<ExperimentRun> BuildPlanningMatrix()
        {
            int[,] combinations = new int[,]
            {
                { -1, -1, -1 },
                { +1, -1, -1 },
                { -1, +1, -1 },
                { +1, +1, -1 },
                { -1, -1, +1 },
                { +1, -1, +1 },
                { -1, +1, +1 },
                { +1, +1, +1 }
            };

            List<ExperimentRun> runs = new List<ExperimentRun>();

            for (int i = 0; i < 8; i++)
            {
                runs.Add(new ExperimentRun
                {
                    OriginalOrder = i + 1,
                    X1 = combinations[i, 0],
                    X2 = combinations[i, 1],
                    X3 = combinations[i, 2]
                });
            }

            return runs;
        }

        public List<ExperimentRun> RandomizeExperiments(List<ExperimentRun> runs)
        {
            var randomized = runs.OrderBy(r => rng.Generate()).ToList();
            for (int i = 0; i < randomized.Count; i++)
            {
                randomized[i].RandomOrder = i + 1;
            }
            return randomized;
        }

        public List<ExperimentRun> RunFullExperiment()
        {
            var planningMatrix = BuildPlanningMatrix();
            var randomizedExperiments = RandomizeExperiments(planningMatrix);

            Log($"Число параллельных испытаний: {parallelCount}", Color.Cyan);
            Log("", Color.White);

            int completed = 0;
            foreach (var exp in randomizedExperiments)
            {
                Log($"Проведение опыта №{exp.RandomOrder} (исходный №{exp.OriginalOrder})...", Color.White);
                Log($"  Факторы: P={exp.X1:F0}, A={exp.X2:F0}, M={exp.X3:F0}", Color.Gray);

                var result = RunExperimentWithParallel(exp.OriginalOrder, exp.X1, exp.X2, exp.X3);

                exp.X2_mean = result.X2_mean;
                exp.X2_variance = result.X2_variance;
                exp.X2_parallel = result.X2_parallel;
                exp.P_value = result.P_value;
                exp.A_value = result.A_value;
                exp.M_value = result.M_value;

                completed++;
                Log($"  Завершен. Площадь криволинейной трапеции: {exp.X2_mean:F4}, Дисперсия: {exp.X2_variance:F8}", Color.Green);
                Log($"  Прогресс: {completed}/{randomizedExperiments.Count} опытов", Color.Cyan);
                Log("", Color.White);
            }

            Log("Эксперимент успешно завершен!", Color.Green);
            Log($"Всего проведено опытов: {randomizedExperiments.Count}", Color.Cyan);
            Log($"Всего параллельных испытаний: {parallelCount * randomizedExperiments.Count}", Color.Cyan);

            return randomizedExperiments;
        }

        public void SaveToCsv(string filePath, List<ExperimentRun> results)
        {
            var sb = new StringBuilder();
            sb.AppendLine("№ опыта;P (код);A (код);M (код);P (натур);A (натур);M (натур);Площадь;Дисперсия");

            foreach (var run in results)
            {
                for (int i = 0; i < run.X2_parallel.Count; i++)
                {
                    sb.AppendLine($"{run.OriginalOrder};{run.X1:F0};{run.X2:F0};{run.X3:F0};{run.P_value:F2};{run.A_value:F4};{run.M_value:F2};{run.X2_parallel[i]:F8};{run.X2_variance:F8}");
                }
            }

            string summaryPath = Path.Combine(
                Path.GetDirectoryName(filePath),
                Path.GetFileNameWithoutExtension(filePath) + "_summary.csv"
            );

            var sbSummary = new StringBuilder();
            sbSummary.AppendLine("№ опыта;P (код);A (код);M (код);P (натур);A (натур);M (натур);Площадь;Дисперсия");
            foreach (var run in results)
            {
                sbSummary.AppendLine($"{run.OriginalOrder};{run.X1:F0};{run.X2:F0};{run.X3:F0};{run.P_value:F2};{run.A_value:F4};{run.M_value:F2};{run.X2_mean:F8};{run.X2_variance:F8}");
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            File.WriteAllText(summaryPath, sbSummary.ToString(), Encoding.UTF8);
        }
    }
}