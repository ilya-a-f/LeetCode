public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var prevIsOdd = !int.IsOddInteger(nums[0]);
        var (odd, even, alter) = (0, 0, 0);

        foreach (var num in nums)
        {
            odd += int.IsOddInteger(num) ? 1 : 0;
            even += int.IsEvenInteger(num) ? 1 : 0;

            if (int.IsOddInteger(num) != prevIsOdd)
            {
                alter += 1;
                prevIsOdd = int.IsOddInteger(num);
            }
        }

        return new[] { odd, even, alter }.Max();
    }
}