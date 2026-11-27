using static System.Globalization.CultureInfo;

public class Solution
{
    public IList<string> SimplifiedFractions(int n)
    {
        var result = new List<string>(n * n);

        for (var num = 1; num < n; num++)
        {
            for (var den = num + 1; den <= n; den++)
            {
                if (GCD(num, den) == 1)
                    result.Add(string.Create(InvariantCulture, $"{num}/{den}"));
            }
        }

        return result;

        static int GCD(int a, int b)
        {
            while (b != 0)
                (a, b) = (b, a % b);

            return a;
        }
    }
}