public class Solution
{
    public int[] GetSneakyNumbers(int[] nums)
    {
        var index = 0;
        var result = new int[2];

        for (var i = 0; i < nums.Length - 1; i++)
        for (var j = i + 1; j < nums.Length; j++)
        {
            if (nums[i] == nums[j])
                result[index++] = nums[i];
        }

        return result;
    }
}