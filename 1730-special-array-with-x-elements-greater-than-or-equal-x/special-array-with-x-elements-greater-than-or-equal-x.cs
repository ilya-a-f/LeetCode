public class Solution
{
    public int SpecialArray(int[] nums)
    {
        Array.Sort(nums);
        Array.Reverse(nums);
        var index = nums.TakeWhile((c, i) => c > i).Count();
        //Console.WriteLine(index);
        //Console.WriteLine(string.Join(",", nums));
        return index < nums.Length && nums[index] == index ? -1 : index;
    }
}