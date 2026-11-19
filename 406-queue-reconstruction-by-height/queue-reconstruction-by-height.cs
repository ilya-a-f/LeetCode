public class Solution
{
    public int[][] ReconstructQueue(int[][] people)
    {
        var n = people.Length;
        var result = new int[n][];
        Array.Sort(people, (a, b) =>
            a[0] - b[0] != 0 ? a[0] - b[0] : b[1] - a[1]);

        for (var i = 0; i < n; i++)
        {
            var h = people[i][0];
            var k = people[i][1];

            for (var j = 0; j < n; j++)
            {
                if (result[j]?[0] < h)
                    continue;

                if (k-- == 0)
                {
                    result[j] = people[i];
                    break;
                }
            }
        }

        return result;
    }
}