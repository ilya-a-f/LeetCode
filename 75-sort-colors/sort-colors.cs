public class Solution
{
    public void SortColors(int[] nums)
    {
        var low = 0;
        var curr = 0;
        var high = nums.Length;
        var swap = (int i, int j) =>
            (nums[i], nums[j]) = (nums[j], nums[i]);

        while (curr < high)
        {
            _ = nums[curr] switch
            {
                0 => swap(curr++, low++),
                1 => swap(curr, curr++),
                2 => swap(curr, --high),
            };
        }
    }
}