public class Solution
{
    public int[][] HighFive(int[][] items)
    {
        var order = items.OrderBy(it => it[0])
                .ThenByDescending(it => it[1]);

        var result = new List<int[]>();
        var count = 0;

        foreach (var item in order)
        {
            var id = item[0];
            var score = item[1];

            if (result.Count == 0 || result[^1][0] != id)
            {
                if (result.Count > 0)
                    result[^1][1] /= 5;

                count = 1;
                result.Add([id, score]);
            }
            else if (count++ < 5)
            {
                result[^1][1] += score;
            }
        }

        result[^1][1] /= 5;
        return result.ToArray();
    }
}