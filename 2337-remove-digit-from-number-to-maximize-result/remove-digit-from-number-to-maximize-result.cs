public class Solution
{
    public string RemoveDigit(string number, char digit)
    {
        var index = -1;
        var result = string.Empty;

        while ((index = number.IndexOf(digit, index + 1)) != -1)
        {
            var candidate = number.Substring(0, index) + number.Substring(index + 1);

            if (string.CompareOrdinal(result, candidate) < 0)
                result = candidate;
        }

        return result;
    }
}