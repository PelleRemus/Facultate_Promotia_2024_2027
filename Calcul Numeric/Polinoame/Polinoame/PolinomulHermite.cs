namespace Polinoame;

public class PolinomulHermite: Polinom
{
    public decimal[] df;
    public PolinomulHermite(int n, decimal[] x, decimal[] f, decimal[] df)
        : base(n, x, f)
    {
        this.df = df;
    }

    public override void CalcularePuncte()
    {
        // Algoritm
    }
}
