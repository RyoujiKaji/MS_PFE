using System;

namespace Lb8
{
    public class RungeKuttaSolver
    {
        public delegate double[] SystemEquations(double t, double[] x);
        private readonly int _order;
        public bool IsEventsEnabled { get; set; } = true;

        //public event EventHandler<CalculationEventArgs> NewDataCalculated;

        public RungeKuttaSolver(int order)
        {
            _order = order;
        }
        public double[] NextState(SystemEquations equations, double t, double[] x, double h)
        {
            double[] k1 = equations(t, x);

            double[] k2 = equations(t + h / 2.0, CalcX(x, k1, h / 2.0));

            double[] k3 = equations(t + h / 2.0, CalcX(x, k2, h / 2.0));

            double[] k4 = equations(t + h, CalcX(x, k3, h));

            double[] result = new double[_order];
            for (int j = 0; j < _order; j++)
            {
                result[j] = x[j] + (h / 6.0) * (k1[j] + 2.0 * k2[j] + 2.0 * k3[j] + k4[j]);
            }
            return result;
        }

        public double[] Solve(SystemEquations equations, double t0, double[] x0, double T, double h, double outputStep = 1)
        {
            double[] x = (double[])x0.Clone();
            double t = t0;
            double lastReportTime = t0 - outputStep;

            while (t < T)
            {
                // Вывод данных с заданным шагом отрисовки
                if (IsEventsEnabled && (t - lastReportTime >= outputStep || t >= T))
                {
                  //  NewDataCalculated?.Invoke(this, new CalculationEventArgs(t, (double[])x.Clone()));
                    lastReportTime = t;
                }

                double currentH = (t + h > T) ? (T - t) : h;
                x = NextState(equations, t, x, currentH);
                t += currentH;
            }

            //Ввывод последней точки, если стоит вывод
           // if (IsEventsEnabled)
               // NewDataCalculated?.Invoke(this, new CalculationEventArgs(t, (double[])x.Clone()));

            return x;
        }

        public (double[] result, double delta, double h) SolveWithStepSelection(SystemEquations equations, double[] x0, double T, double initialH, int targetVarIndex)
        {
            double h = initialH;
            double delta;
            double[] resH, resHalfH;

            bool wasEnabled = IsEventsEnabled;
            IsEventsEnabled = false;

            do
            {
                resH = Solve(equations, 0, x0, T, h, T + 1);
                resHalfH = Solve(equations, 0, x0, T, h / 2.0, T + 1);

                double v1 = resH[targetVarIndex];
                double v2 = resHalfH[targetVarIndex];

                //погрешность
                delta = (Math.Abs(v2) < 1e-10) ? Math.Abs(v1 - v2) : Math.Abs((v1 - v2) / v2) * 100;

                if (delta > 1.0) h /= 2.0;

                if (h < 1e-10) break; // Защита от бесконечного цикла
            } while (delta > 1.0);

            IsEventsEnabled = wasEnabled;
            return (resHalfH, delta, h);
        }

        private double[] CalcX(double[] x, double[] k, double coeff)
        {
            double[] r = new double[_order];
            for (int i = 0; i < _order; i++)
                r[i] = x[i] + coeff * k[i];
            return r;
        }
    }
}