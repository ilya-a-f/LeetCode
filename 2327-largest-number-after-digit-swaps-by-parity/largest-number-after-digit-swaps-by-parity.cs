public class Solution
{
    public int LargestInteger(int num)
    {
        var number = num.ToString().Select(c => c - '0').ToList();
        var digits = new Stack<int>[]
        {
            new(number.Where(int.IsEvenInteger).Order()),
            new(number.Where(int.IsOddInteger).Order()),
        };

        return number.Aggregate(0, (a, d) => a * 10 + digits[d % 2].Pop());
    }
}