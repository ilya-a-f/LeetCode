public class Solution
{
    public int[][] Permute(int n)
    {
        var result = new List<int[]>();
        var picked = new bool[n];
        var buffer = new int[n];
        BacktrackingSearch();
        return [..result];

        void BacktrackingSearch(int i = 0)
        {
            if (i == n)
            {
                result.Add([..buffer]);
                return;
            }

            for (var num = 1; num <= n; num++)
            {
                if (picked[num - 1])
                    continue;

                if (i > 0 && buffer[i - 1] % 2 == num % 2)
                    continue;

                buffer[i] = num;
                picked[num - 1] = true;
                BacktrackingSearch(i + 1);
                picked[num - 1] = false;
            }
        }
    }
}