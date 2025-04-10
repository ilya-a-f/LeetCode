public class Solution
{
    public int[] TransformArray(int[] nums) =>
    [
        ..Enumerable.Repeat(0, nums.Count(int.IsEvenInteger)),
        ..Enumerable.Repeat(1, nums.Count(int.IsOddInteger))
    ];
}