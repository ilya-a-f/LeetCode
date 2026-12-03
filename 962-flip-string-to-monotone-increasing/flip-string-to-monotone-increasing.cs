public class Solution
{
    public int MinFlipsMonoIncr(string s)
    {
        var count0 = 0;
        var count1 = 0;
        var result = count0 = s.Count('0');

        foreach (var c in s)
        {
            if (c == '0')
                count0--;
            else
                count1++;

            result = Math.Min(result, count0 + count1);
        }

        return result;
    }
}