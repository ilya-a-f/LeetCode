public class NumArray
{
    private int[] sums = null;

    public NumArray(int[] nums)
    {
        sums = new int[nums.Length + 1];

        for (var i = 0; i < nums.Length; i++)
            sums[i + 1] = nums[i] + sums[i];
    }
    
    public int SumRange(int left, int right) =>
        sums[right + 1] - sums[left];
}
