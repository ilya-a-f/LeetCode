public class Solution
{
    public IList<string> SimplifiedFractions(int n)
    {
        var result = new List<string>();

        for (var nom = 1; nom < n; nom++)
        for (var den = nom + 1; den <= n; den++)
        {
            if (GCD(nom, den) == 1)
                result.Add($"{nom}/{den}");
        }

        return result;

        int GCD(int a, int b)
        {
            while (b != 0)
                (a, b) = (b, a % b);

            return a;
        }
    }
}