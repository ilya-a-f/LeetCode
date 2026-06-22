public class Solution
{
    public int CompareBitonicSums(int[] nums)
    {
        var sumInc = 0L;
        var sumDec = 0L;
        var n = nums.Length;
        var p = nums.Length - 1;

        for (var i = 0; i < nums.Length; i++)
        {
            sumInc += (i == 0 || nums[i - 1] < nums[i]) ? nums[i] : 0;
            sumDec += (i == p || nums[i + 1] < nums[i]) ? nums[i] : 0;
        }

        return (sumInc - sumDec) switch
        {
            > 0 =>  0,
            < 0 =>  1,
              _ => -1,
        };
    }
}