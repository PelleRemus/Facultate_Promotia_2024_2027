namespace Polinoame;

public class SplinePoligonal : Polinom
{
    public SplinePoligonal(int n, decimal[] x, decimal[] y)
        : base(n, x, y)
    { }

    public override void CalcularePuncte()
    {
        // a si b, capetele intervalului
        decimal a = x[0], b = x[n];

        // h este distanta dintre doua valori x consecutive pentru cele 1000 de puncte pe care le calculam
        decimal h = (b - a) / (nrPuncte - 1);

        // Vom avea nevoie si de distantele dintre x-urile primite, care pot fi diferite, de aceea H este vector
        decimal[] H = new decimal[n + 1];
        for (int i = 1; i <= n; i++)
        {
            H[i] = x[i] - x[i - 1];
        }

        // Pentru fiecare dintre cele 1000 de puncte...
        for (int k = 0; k < nrPuncte; k++)
        {
            // ... calculam valoarea de pe axa Ox in vectorul u
            u[k] = a + k * h;

            // Pentru fiecare subinterval...
            for (int j = 1; j <= n; j++)
            {
                // ... verificam daca suntem in subintervalul corect...
                if (x[j - 1] <= u[k] && u[k] <= x[j])
                {
                    // ... si calculam valoarea de pe axa Oy
                    f[k] = y[j - 1] + (y[j] - y[j - 1]) / H[j] * (u[k] - x[j - 1]);
                    // Putem folosi "break" deoarece nu ne putem afla decat intr-un subinterval
                    break;
                }
            }
        }

        // Initializam F[0] si copiem valorile din f in F[0],
        // deoarece avem nevoie de acesta pentru afisatul punctelor
        F = new decimal[1][];
        F[0] = new decimal[nrPuncte];
        Array.Copy(f, F[0], nrPuncte);
    }
}
