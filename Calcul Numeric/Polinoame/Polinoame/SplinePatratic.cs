namespace Polinoame
{
    internal class SplinePatratic : Polinom
    {
        public SplinePatratic(int n, decimal[] x, decimal[] y)
            : base(n, x, y)
        { }

        public override void CalcularePuncte()
        {
            decimal a = x[0], b = x[n];
            decimal h = (b - a) / (nrPuncte - 1);

            decimal[] H = new decimal[n + 1];
            for (int i = 1; i <= n; i++)
            {
                H[i] = x[i] - x[i - 1];
            }

            // Pentru spline-ul patratic, diferenta este ca trebuie sa calculam valorile lui m,
            // care ne ajuta la calcularea coeficientilor pantelor spline-ului
            decimal[] m = new decimal[n + 1];
            m[0] = (2 * H[1] + H[2]) / (H[1] * (H[1] + H[2])) * (y[1] - y[0])
                - H[1] / (H[1] * (H[1] + H[2])) * (y[2] - y[1]);

            for (int i = 1; i <= n; i++)
            {
                m[i] = 2 / H[i] * (y[i] - y[i - 1]) - m[i - 1];
            }

            for (int k = 0; k < nrPuncte; k++)
            {
                u[k] = a + k * h;

                for (int j = 1; j <= n; j++)
                {
                    if (x[j - 1] <= u[k] && u[k] <= x[j])
                    {
                        // Observam ca formula pentru valoarea de pe axa Oy foloseste m-urile calculate adineauri
                        f[k] = (m[j] - m[j - 1]) / (2 * H[j]) * (u[k] - x[j - 1]) * (u[k] - x[j - 1])
                            + m[j - 1] * (u[k] - x[j - 1]) + y[j - 1];
                        break;
                    }
                }
            }

            F = new decimal[1][];
            F[0] = new decimal[nrPuncte];
            Array.Copy(f, F[0], nrPuncte);
        }
    }
}