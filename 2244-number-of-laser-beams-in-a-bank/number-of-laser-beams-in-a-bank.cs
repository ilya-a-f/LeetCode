public class Solution
{
    public int NumberOfBeams(string[] bank)
    {
        var prev = 0;
        var result = 0;

        foreach (var row in bank)
        {
            var cur = row.Sum(c => c - '0');
            if (cur != 0)
            {
                result += prev * cur;
                prev = cur;
            }
        }

        return result;
    }
}