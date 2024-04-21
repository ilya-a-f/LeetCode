public class Solution
{
    public string TriangleType(int[] nums) => nums.Order().ToArray() switch
    {
        [var a, var b, var c] when a + b <= c       => "none",
        [var a, var b, var c] when a == b && b == c => "equilateral",
        [var a, var b, var c] when a == b || b == c => "isosceles",
        [var a, var b, var c]                       => "scalene",
        _ => throw new InvalidOperationException(),
    };
}