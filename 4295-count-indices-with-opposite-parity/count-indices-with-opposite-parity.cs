public class Solution
{
    public int[] CountOppositeParity(int[] nums)
    {
        var odd = 0;
        var n = nums.Length;
        var answer = new int[n];

        for (var i = n - 1; i >= 0; i--)
        {
            if (int.IsOddInteger(nums[i]))
                answer[i] = n - i - 1 - odd;
            else
                answer[i] = odd;

            odd += nums[i] % 2;
        }

        return answer;
    }
}