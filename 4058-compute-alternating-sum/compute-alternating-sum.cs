public class Solution
{
    public int AlternatingSum(int[] nums) =>
        nums.Select((num, i) => int.IsEvenInteger(i) ? num : -num).Sum();
}