public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var (odd, even, alternating) = (0, 0, 0);
        var prevIsOdd = !int.IsOddInteger(nums[0]);

        foreach (var num in nums)
        {
            odd += int.IsOddInteger(num) ? 1 : 0;
            even += int.IsEvenInteger(num) ? 1 : 0;

            if (int.IsOddInteger(num) != prevIsOdd)
            {
                prevIsOdd = int.IsOddInteger(num);
                alternating += 1;
            }
        }

        return new[] { odd, even, alternating }.Max();
    }
}