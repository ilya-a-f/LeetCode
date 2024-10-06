public class Solution
{
    static readonly IComparer<string> comparer =
        Comparer<string>.Create((a, b) =>
            (b + a).CompareTo(a + b));

    public string LargestNumber(int[] nums)
    {
        var arr = Array.ConvertAll(nums, num => $"{num}");
        Array.Sort(arr, comparer);
        return arr[0] == "0" ? "0" : string.Concat(arr);
    }
}