public class Solution
{
    public string Reformat(string s)
    {
        var l1 = s.Where(char.IsDigit).ToList();
        var l2 = s.Where(char.IsLetter).ToList();

        if (Math.Abs(l1.Count - l2.Count) > 1)
            return string.Empty;

        if (l1.Count < l2.Count)
            (l1, l2) = (l2, l1);

        var result = l1.Zip(l2, (a, b) => $"{a}{b}");
        if (l1.Count != l2.Count)
            result = result.Append($"{l1[^1]}");

        return string.Concat(result);
    }
}