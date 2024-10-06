public class Solution
{
    public int MaxGoodNumber(int[] nums)
    {
        var comparer = Comparer<string>.Create(
            (a, b) => (a + b).CompareTo(b + a));

        var arr = nums
            .Select(n => Convert.ToString(n, 2))
            .OrderDescending(comparer)
            .ToArray();
        
        var num = string.Concat(arr);
        return Convert.ToInt32(num, 2);    
    }
}