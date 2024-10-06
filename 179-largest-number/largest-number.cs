public class Solution
{
    public string LargestNumber(int[] nums)
    {
        var arr = Array.ConvertAll(nums, Convert.ToString);
        Array.Sort(arr, (a, b) => (b + a).CompareTo(a + b));
        return arr[0] == "0" ? "0" : string.Concat(arr);
    }
}