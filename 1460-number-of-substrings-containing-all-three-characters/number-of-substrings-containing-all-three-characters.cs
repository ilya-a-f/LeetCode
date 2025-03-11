public class Solution
{
    public int NumberOfSubstrings(string s)
    {
        const int size = 'c' - 'a' + 1;
        var last = new int[size];
        Array.Fill(last, int.MinValue);
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            last[s[i] - 'a'] = i;
            var start = last.Min();

            if (start != int.MinValue)
                result += start + 1;
        }

        return result;
    }
}