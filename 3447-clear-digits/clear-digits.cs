public class Solution
{
    public string ClearDigits(string s)
    {
        var result = new StringBuilder();

        foreach (var c in s)
        {
            switch (c)
            {
                case >= 'a' and <= 'z':
                    result.Append(c);
                    break;

                case >= '0' and <= '9' when result.Length > 0:
                    result.Length -= 1;
                    break;

                default:
                    throw new Exception("Invalid input");
            }
        }

        return result.ToString();
    }
}