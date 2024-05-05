public class Solution
{
    public string ReformatNumber(string number)
    {
        var digits = number.Where(char.IsDigit);
        var groups = digits.Chunk(3).Select(c => string.Concat(c));
        var result = new StringBuilder().AppendJoin("-", groups);
        
        if (result[^2] == '-')
        {
            result[^2] = result[^3];
            result[^3] = '-';
        }

        return result.ToString();
    }
}