namespace Polinoame;

public class PolinomulBernstein : Polinom
{
    public Func<decimal, decimal> func;
    public PolinomulBernstein(int n, decimal[] x, decimal[] f, Func<decimal, decimal> func)
        : base(n, x, f)
    {
        this.func = func;
    }

    public override void CalcularePuncte()
    {
        // Calculam valorile de pe axa Ox pentru punctele pe care le vom calcula
        decimal h = (x[1] - x[0]) / (nrPuncte - 1);
        for (int i = 0; i < nrPuncte; i++)
        {
            u[i] = x[0] + i * h;
        }

        // Calculam factorialul o singura data pana la cea mai mare valoare folosita, pentru a putea fi folosit la restul calculelor
        decimal[] fact = new decimal[n + 1];
        fact[0] = 1;
        for (int i = 1; i <= n; i++)
        {
            fact[i] = fact[i - 1] * i;
        }

        // i reprezinta gradul polinomului; trecem prin fiecare dintre acestea pentru a le calcula
        for (int i = 0; i <= n; i++)
        {
            F[i] = new decimal[nrPuncte]; // initializare

            // Calculam valorile tuturor punctelor, iterand cu j
            for (int j = 0; j < nrPuncte; j++)
            {
                // Cand i este 0, initializam pur si simplu cu 1, pentru a nu avea erori in cod
                if (i == 0)
                {
                    F[i][j] = 1;
                    continue;
                }

                decimal sum = 0; // Suma aceea mare din formula
                for (int k = 0; k <= i; k++)
                {
                    decimal comb = fact[i] / (fact[k] * fact[i - k]); // Combinari de i luate cate k
                    // formula pentru p[m,k]
                    decimal p = comb * u[j].Power(k) * (1 - u[j]).Power(i - k);
                    // formula din interiorul sumei
                    sum += p * func((decimal)k / i);
                }
                // valoarea lui B_i este direct suma respectiva
                F[i][j] = sum;
            }
        }
    }
}
