public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        var odds = nums.Count(int.IsOddInteger);
        var evens = nums.Count(int.IsEvenInteger);
        return
        [
            ..Enumerable.Repeat(0, evens),
            ..Enumerable.Repeat(1, odds)
        ];
    }
}