public class Solution
{
    public string Reformat(string s)
    {
        var digits = s.Where(char.IsDigit).ToList();
        var letters = s.Where(char.IsLetter).ToList();

        if (Math.Abs(digits.Count - letters.Count) > 1)
            return string.Empty;

        var result = new StringBuilder(s.Length);

        for (var i = 0; i < s.Length; i++)
        {
            var b = int.IsEvenInteger(i) ^ digits.Count < letters.Count;
            result.Append(b ? digits[i / 2] : letters[i / 2]);
        }

        return result.ToString();
    }
}