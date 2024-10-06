public class Solution
{
    public int MaxGoodNumber(int[] nums)
    {
        var comparer = Comparer<string>.Create((a, b) =>
            (Convert.ToInt32(a + b, 2)).CompareTo(Convert.ToInt32(b + a, 2)));

        var arr = nums
            .Select(n => Convert.ToString(n, 2))
            .OrderDescending(comparer)
            .ToArray();
        
        Console.WriteLine(string.Join(",",arr));
        
        var num = string.Concat(arr);
        return Convert.ToInt32(num, 2);    
    }
}