public class Solution
{
    public int LargestInteger(int num)
    {
        var str = num.ToString().Select(c => c - '0');
        var evens = str.Where(int.IsEvenInteger).Order().ToList();
        var odds = str.Where(int.IsOddInteger).Order().ToList();
        var result = 0;

        foreach (var d in str)
        {
            var digits = int.IsEvenInteger(d) ? evens : odds;
            result = result * 10 + digits[^1];
            digits.RemoveAt(digits.Count - 1);
        }

        return result;
    }
}