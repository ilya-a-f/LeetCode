public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var odd = 0;
        var even = 0;
        var alter = 0;
        int? prev = null;

        foreach (var num in nums)
        {
            odd += int.IsOddInteger(num) ? 1 : 0;
            even += int.IsEvenInteger(num) ? 1 : 0;

            if (((num ^ prev) & 1) != 0)
            {
                alter += 1;
                prev = num;
            }
        }

        return new[] { odd, even, alter }.Max();
    }
}