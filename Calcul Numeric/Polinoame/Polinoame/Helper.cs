namespace Polinoame;

public static class Helper
{
    public static decimal Power(this decimal x, int p)
    {
        decimal power = 1;
        for (int i = 0; i < p; i++)
        {
            power *= x;
        }
        return power;
    }
}
