public class Solution
{
    public string ReformatNumber(string number)
    {
        var result = new StringBuilder()
            .AppendJoin("-", number.Where(char.IsDigit).Chunk(3).Select(c => string.Concat(c)));
        
        if (result[^2] == '-')
        {
            result[^2] = result[^3];
            result[^3] = '-';
        }

        return result.ToString();
    }
}