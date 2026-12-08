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
        // Algoritm
    }
}
