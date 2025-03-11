public class Solution
{
    const int size = 'c' - 'a' + 1;

    public int NumberOfSubstrings(string s)
    {
        var last = new int[size];
        Array.Fill(last, -1);
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            last[s[i] - 'a'] = i;
            var start = last.Min();
            result += start + 1;
        }

        return result;
    }
}