public class Solution
{
    public int[][] Permute(int n)
    {
        var current = new int[n];
        var picked = new bool[n];
        var result = new List<int[]>();
        BacktrackingSearch();
        return result.ToArray();

        void BacktrackingSearch(int i = 0)
        {
            if (i == n)
            {
                result.Add([..current]);
                return;
            }

            for (var num = 1; num <= n; num++)
            {
                if (picked[num - 1])
                    continue;

                if (i > 0 && current[i - 1] % 2 == num % 2)
                    continue;

                current[i] = num;
                picked[num - 1] = true;
                BacktrackingSearch(i + 1);
                picked[num - 1] = false;
            }
        }
    }
}