public class Solution
{
    public int[][] ReconstructQueue(int[][] people)
    {
        var n = people.Length;
        var result = new int[n][];

        Array.Sort(people, (a, b) =>
            a[0] != b[0] ?
            a[0] -  b[0] :
            b[1] -  a[1]);

        foreach (var person in people)
        {
            var k = person[1];

            for (var j = 0; j < n; j++)
            {
                if (result[j] == null && k-- == 0)
                {
                    result[j] = person;
                    break;
                }
            }
        }

        return result;
    }
}