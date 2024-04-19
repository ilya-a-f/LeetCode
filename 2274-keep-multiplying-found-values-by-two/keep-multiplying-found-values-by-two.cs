public class Solution
{
    public int FindFinalValue(int[] nums, int original)
    {
        Array.Sort(nums);

        while (Array.BinarySearch(nums, original) >= 0)
            original *= 2;

        return original;
    }
}