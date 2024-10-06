public class Solution
{
    public string LargestNumber(int[] nums)
    {
        if (nums.All(n => n == 0))
            return "0";

        var arr = Array.ConvertAll(nums, Convert.ToString);
        Array.Sort(arr, (a, b) => (b + a).CompareTo(a + b));
        return string.Concat(arr);
    }
}