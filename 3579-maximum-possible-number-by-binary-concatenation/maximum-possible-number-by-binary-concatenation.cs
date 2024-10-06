public class Solution
{
    static readonly IComparer<string> comparer =
        Comparer<string>.Create((a, b) =>
            (a + b).CompareTo(b + a));

    public int MaxGoodNumber(int[] nums) => nums
        .Select(n => Convert.ToString(n, 2))        
        .OrderDescending(comparer)
        .Aggregate("", (a, s) => a + s, n => Convert.ToInt32(n, 2));
}