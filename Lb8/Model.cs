using System;

namespace Lb8
{
    public class Model
    {
        // Текущие параметры модели
        private double P, A, M, U, CX, CY, M1, M2, G;

        public Model()
        {
            SetNominalParameters();
        }

        public void SetNominalParameters()
        {
            P = ModelConstants.P;
            A = ModelConstants.A;
            M = ModelConstants.M;
            U = ModelConstants.U;
            CX = ModelConstants.CX;
            CY = ModelConstants.CY;
            M1 = ModelConstants.M1;
            M2 = ModelConstants.M2;
            G = ModelConstants.G;
        }

        public void SetParameters(double p, double a, double m, double u)
        {
            P = p;
            A = a;
            M = m;
            U = u;
        }

        public double[] ModelEquations(double t, double[] x)
        {
            double[] dx = new double[5];
            double denominator = M - U * t;

            if (denominator <= 0) return new double[5] { 0, 0, 0, 0, 0 };

            dx[0] = -G * Math.Sin(x[1]) + (P - A * CX * Math.Pow(x[0], 2)) / denominator;
            dx[1] = (-G + (P * Math.Sin(x[4] - x[1]) + A * CY * Math.Pow(x[0], 2)) / denominator) / Math.Max(x[0], 0.01);
            dx[2] = (ModelConstants.M1 * A * (x[1] - x[4]) * Math.Pow(x[0], 2) - ModelConstants.M2 * A * Math.Pow(x[0], 2) * x[2]) / denominator;
            dx[3] = x[0] * Math.Sin(x[1]);
            dx[4] = x[2];

            return dx;
        }
    }
}