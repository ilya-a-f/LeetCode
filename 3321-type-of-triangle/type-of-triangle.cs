public class Solution
{
    public string TriangleType(int[] nums) => nums switch    
    {
        [var a, var b, var c] when a + b <= c || a + c <= b || b + c <= a => "none",
        [var a, var b, var c] when a == b && b == c && a == c => "equilateral",
        [var a, var b, var c] when a == b || b == c || a == c => "isosceles",
        _ => "scalene",
    };
}