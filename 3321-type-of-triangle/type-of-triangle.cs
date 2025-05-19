public class Solution
{
    enum Triangle { none, equilateral, isosceles, scalene };

    public string TriangleType(int[] nums)
    {
        CheckAndSwap(ref nums[0], ref nums[1]);
        CheckAndSwap(ref nums[1], ref nums[2]);
        CheckAndSwap(ref nums[0], ref nums[1]);

        var type = (nums[0], nums[1], nums[2]) switch
        {
            var (a, b, c) when (a + b <= c)       => Triangle.none,
            var (a, b, c) when (a == b && b == c) => Triangle.equilateral,
            var (a, b, c) when (a == b || b == c) => Triangle.isosceles,
            var (a, b, c)                         => Triangle.scalene,
        };

        return type.ToString();

        void CheckAndSwap(ref int x, ref int y)
        {
            if (x > y)
                (x, y) = (y, x);
        }
    }
}