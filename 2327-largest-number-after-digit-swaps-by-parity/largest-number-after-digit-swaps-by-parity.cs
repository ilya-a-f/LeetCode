public class Solution
{
    public int LargestInteger(int num)
    {
        var digits = num.ToString().Select(c => c - '0').ToList();

        var evenodd = new Stack<int>[]
        {
            new(digits.Where(int.IsEvenInteger).Order()),
            new(digits.Where(int.IsOddInteger).Order()),
        };

        return digits.Aggregate(0, (a, d) => a * 10 + evenodd[d % 2].Pop());
    }
}