public class Solution
{
    public void SortColors(int[] nums)
    {
        var low = -1;
        var high = nums.Length;
        var curr = 0;

        while (curr < high)
        {
            _ = nums[curr] switch
            {
                0 => Swap(curr++, ++low),
                1 => Swap(curr, curr++),
                2 => Swap(curr, --high),
            };
        }

        ValueTuple<int, int> Swap(int i, int j) =>
            (nums[i], nums[j]) = (nums[j], nums[i]);
    }
}