public class Solution
{
    public int CompareBitonicSums(int[] nums)
    {
        var difference = 0L;
        var n = nums.Length;
        var p = nums.Length - 1;

        for (var i = 0; i < nums.Length; i++)
        {
            var prev = i == 0 ? int.MinValue : nums[i - 1];
            var next = i == p ? int.MinValue : nums[i + 1];

            if (prev < nums[i] && nums[i] < next)
                difference += nums[i];

            if (prev > nums[i] && nums[i] > next)
                difference -= nums[i];
        }

        return difference switch
        {
            > 0 =>  0,
            < 0 =>  1,
              _ => -1,
        };
    }
}