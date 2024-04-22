public class Solution
{
    public string Reformat(string s)
    {
        var l1 = s.Where(char.IsDigit).ToList();
        var l2 = s.Where(char.IsLetter).ToList();

        if (Math.Abs(l1.Count - l2.Count) > 1)
            return string.Empty;

        var result = new StringBuilder(s.Length);

        for (var i = 0; i < s.Length; i++)
        {
            var b = int.IsEvenInteger(i) ^ l1.Count < l2.Count;
            result.Append(b ? l1[i / 2] : l2[i / 2]);
        }

        return result.ToString();
    }
}