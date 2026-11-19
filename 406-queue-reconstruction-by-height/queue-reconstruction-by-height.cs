public class Solution
{
    public int[][] ReconstructQueue(int[][] people)
    {
        var n = people.Length;
        var result = new int[n][];

        Array.Sort(people, (a, b) =>
            a[0] != b[0] ?
            a[0] -  b[0] :
            a[1] -  b[1]);

        for (var i = 0; i < n; i++)
        {
            var h = people[i][0];
            var k = people[i][1];

            for (var j = 0; j < n && k >= 0; j++)
            {
                if (result[j] == null ||
                    result[j][0] >= h)
                {
                    if (k-- == 0)
                        result[j] = people[i];
                }
            }
        }

        return result;
    }
}