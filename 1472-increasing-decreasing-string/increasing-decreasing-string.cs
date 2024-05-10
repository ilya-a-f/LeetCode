public class Solution
{
    public string SortString(string s)
    {
        var chars = new SortedList<char, int>();
        var result = new StringBuilder(s.Length);

        foreach (var c in s)
        {
            chars.TryAdd(c, 0);
            chars[c] += 1;
        }

        while (result.Length < s.Length)
        {
            // increasing
            for (var i = 0; i < chars.Count; i++)
                TryAppendCharAt(i);
            
            // decreasing
            for (var i = chars.Count - 1; i >= 0; i--)
                TryAppendCharAt(i);
        }

        return result.ToString();

        bool TryAppendCharAt(int i)
        {
            var key = chars.GetKeyAtIndex(i);
            var val = chars.GetValueAtIndex(i);

            if (val > 0)
            {
                result.Append(key);
                chars.SetValueAtIndex(i, val - 1);
                return true;
            }
            else
                return false;
        }
    }
}