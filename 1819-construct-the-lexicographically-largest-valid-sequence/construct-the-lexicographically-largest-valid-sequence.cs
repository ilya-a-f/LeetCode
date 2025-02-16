public class Solution
{
    public int[] ConstructDistancedSequence(int n)
    {
        var result = new int[2 * n - 1];
        var visited = new bool[n + 1];
        Search(index: 0);
        return result;

        bool Search(int index)
        {
            if (index == result.Length)
                return true;

            if (result[index] != 0)
                return Search(index + 1);

            for (var i = n; i >= 1; i--)
            {
                var distance = i == 1 ? 0 : i;

                if (!visited[i] &&
                    index + distance < result.Length &&
                    result[index + distance] == 0)
                {
                    result[index] = i;
                    result[index + distance] = i;
                    visited[i] = true;

                    if (Search(index + 1))
                        return true;

                    result[index] = 0;
                    result[index + distance] = 0;
                    visited[i] = false;
                }
            }

            return false;
        }
    }
}