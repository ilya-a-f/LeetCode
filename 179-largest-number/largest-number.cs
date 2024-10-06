public class Solution
{
    public string LargestNumber(int[] nums)
    {
        if (nums.All(n => n == 0))
            return "0";

        var comparer = Comparer<int>.Create((a, b) =>
             $"{b}{a}".CompareTo($"{a}{b}"));

        Array.Sort(nums, comparer);
        return string.Concat(nums);
    }
}