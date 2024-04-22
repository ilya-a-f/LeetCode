public class Solution
{
    public string Reformat(string s)
    {
        var l1 = s.Where(char.IsDigit).ToList();
        var l2 = s.Where(char.IsLetter).ToList();

        if (Math.Abs(l1.Count - l2.Count) > 1)
            return string.Empty;

        if (l1.Count - l2.Count < 0)
            (l1, l2) = (l2, l1);

        var result = new StringBuilder();
        for (var i = 0; i < s.Length; i++)
            result.Append((i & 1) == 0 ? l1[i / 2] : l2[i / 2]);

        return result.ToString();
    }
}