public class Solution
{
    public int[][] Permute(int n)
    {
        var current = new int[n];
        var visited = new bool[n];
        var result = new List<int[]>();
        Search(index: 0);
        return result.ToArray();

        void Search(int index)
        {
            if (index == n)
            {
                result.Add([..current]);
                return;
            }

            for (var i = 1; i <= n; i++)
            {
                if (visited[i - 1])
                    continue;

                if (index > 0 && current[index - 1] % 2 == i % 2)
                    continue;

                visited[i - 1] = true;
                current[index] = i;
                Search(index + 1);
                visited[i - 1] = false;
            }
        }
    }
}