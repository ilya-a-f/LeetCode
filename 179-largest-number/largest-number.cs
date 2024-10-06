public class Solution
{
    static readonly IComparer<string> comparer =
        Comparer<string>.Create((a, b) =>
            (b + a).CompareTo(a + b));

    public string LargestNumber(int[] nums)
    {
        if (nums.All(num => num == 0))
            return "0";

        var arr = Array.ConvertAll(nums, Convert.ToString);
        Array.Sort(arr, comparer);
        return string.Concat(arr);
    }
}