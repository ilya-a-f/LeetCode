public class Solution
{
    public bool PhonePrefix(string[] numbers)
    {
        var prefixes = new List<string>();

        foreach (var number in numbers.Order())
        {
            if (prefixes.Any(number.StartsWith))
                return false;

            prefixes.Add(number);
        }

        return true;
    }
}