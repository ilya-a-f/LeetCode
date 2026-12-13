public class Solution
{
    public void WiggleSort(int[] nums)
    {
        for (var i = 1; i < nums.Length; i++)
        {
            var needSwap =
                int.IsEvenInteger(i) && nums[i - 1] < nums[i] ||
                int.IsOddInteger (i) && nums[i - 1] > nums[i];

            if (needSwap)
                (nums[i], nums[i - 1]) = (nums[i - 1], nums[i]);
        }
    }
}