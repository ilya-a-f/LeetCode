public class Solution
{
    public int HeightChecker(int[] heights) =>
        heights.Order().Zip(heights).Count(p => p.First != p.Second);    
}