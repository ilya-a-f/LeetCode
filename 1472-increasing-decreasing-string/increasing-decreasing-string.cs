public class Solution
{
    public string SortString(string s)
    {
        var chars = new SortedList<char, int>();

        foreach (var c in s)
        {
            chars.TryAdd(c, 0);
            chars[c] += 1;
        }

        var result = new StringBuilder(s.Length);

        while (result.Length < s.Length)
        {
            for (var i = 0; i < chars.Count; i++)
                AppendCharAt(i);
            
            for (var i = chars.Count - 1; i >= 0; i--)
                AppendCharAt(i);
        }

        return result.ToString();

        void AppendCharAt(int i)
        {
            var chr = chars.GetKeyAtIndex(i);
            var cnt = chars.GetValueAtIndex(i);

            if (cnt > 0)
            {
                result.Append(chr);
                chars.SetValueAtIndex(i, cnt - 1);
            }
        }
    }
}