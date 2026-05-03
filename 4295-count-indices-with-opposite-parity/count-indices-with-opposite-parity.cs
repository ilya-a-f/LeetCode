public class Solution
{
    public int[] CountOppositeParity(int[] nums)
    {
        var n = nums.Length;
        var answer = new int[n];
        var (odd, even) = (0, 0);

        for (var i = 1; i <= n; i++)
        {
            answer[^i] = int.IsEvenInteger(nums[^i]) ? odd : even;
            even += int.IsEvenInteger(nums[^i]) ? 1 : 0;
            odd += int.IsOddInteger(nums[^i]) ? 1 : 0;
        }

        return answer;
    }
}