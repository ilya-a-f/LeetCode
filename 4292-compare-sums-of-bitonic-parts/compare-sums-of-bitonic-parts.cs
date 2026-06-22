public class Solution
{
    public int CompareBitonicSums(int[] nums)
    {
        var difference = 0L;
        var n = nums.Length;
        var p = nums.Length - 1;

        for (var i = 0; i < nums.Length; i++)
        {
            difference += (i == 0 || nums[i - 1] < nums[i]) ? nums[i] : 0;
            difference -= (i == p || nums[i + 1] < nums[i]) ? nums[i] : 0;
        }

        return difference switch
        {
            > 0 =>  0,
            < 0 =>  1,
              _ => -1,
        };
    }
}