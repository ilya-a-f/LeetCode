public class Solution
{
    public int SelfDivisiblePermutationCount(int n)
    {
        var result = 0;
        var used = new bool[n + 1];
        Generate(i: 1);
        return result;

        void Generate(int i)
        {
            if (i > n)
            {
                result += 1;
                return;
            }

            for (var a = 1; a <= n; a++)
            {
                if (used[a])
                    continue;

                if (GCD(a, i) == 1)
                {
                    used[a] = true;
                    Generate(i + 1);
                    used[a] = false;
                }
            }
        }
    }

    int GCD(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);

        return a;
    }
}