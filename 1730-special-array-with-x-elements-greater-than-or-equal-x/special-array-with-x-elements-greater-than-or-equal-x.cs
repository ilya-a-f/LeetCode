public class Solution
{
    public int SpecialArray(int[] nums)
    {
        Array.Sort(nums);
        Array.Reverse(nums);
        var index = nums.TakeWhile((num, i) => num > i).Count();
        return nums.ElementAtOrDefault(index) == index ? -1 : index;
    }
}