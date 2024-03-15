public class Solution {
    public int[] NumberOfPairs(int[] nums)
    {
        var sum = nums
            .GroupBy(num => num).Sum(gr => gr.Count() / 2);
        return new[] { sum, nums.Length - sum * 2 };
        
    }
}