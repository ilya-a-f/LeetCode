public class Solution
{
    public int FirstUniqueEven(int[] nums)
    {
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        for (var i = 0; i < nums.Length; i++)
        {
            if (int.IsEvenInteger(nums[i]) &&
                freq[nums[i]] == 1)
                return nums[i];
        }

        return -1;
    }
}