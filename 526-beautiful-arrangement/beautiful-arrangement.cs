public class Solution
{
    public int CountArrangement(int n)
    {
        var used = new bool[n + 1];
        var result = 0;
        Generate(1);
        return result;

        void Generate(int index)
        {
            if (index == n + 1)
            {
                result += 1;
                return;
            }

            for (var i = 1; i <= n; i++)
            {
                if (used[i])
                    continue;

                if (i % index == 0 || index % i == 0)
                {
                    used[i] = true;
                    Generate(index + 1);
                    used[i] = false;
                }
            }
        }
    }
}