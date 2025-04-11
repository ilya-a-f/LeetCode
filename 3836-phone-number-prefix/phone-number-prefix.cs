public class Solution
{
    public bool PhonePrefix(string[] numbers)
    {
        var prefixes = new HashSet<string>();

        foreach (var number in numbers.Order())
        {
            for (var i = 1; i <= number.Length; i++)
            {
                if (prefixes.Contains(number[..i]))
                    return false;
            }
            
            prefixes.Add(number);
        }

        return true;
    }
}