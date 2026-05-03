public class Solution
{
    public int[] CountOppositeParity(int[] nums)
    {
        var odd = 0;
        var n = nums.Length;
        var answer = new int[n];

        for (var i = n - 1; i >= 0; i--)
        {
            if (int.IsEvenInteger(nums[i]))
                answer[i] = odd;
            else
                answer[i] = n - i - odd - 1;

            odd += nums[i] % 2;
        }

        return answer;
    }
}