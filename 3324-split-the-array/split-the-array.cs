public class Solution
{
    public bool IsPossibleToSplit(int[] nums) => nums
        .GroupBy(num => num)
        .All(gr => gr.Count() <= 2);
}