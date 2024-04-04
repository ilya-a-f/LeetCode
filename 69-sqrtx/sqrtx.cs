public class Solution
{
    public int MySqrt(int x, int left = 0, int right = int.MaxValue) =>
        left > right ? right :
            (left + (right - left) / 2) switch
            {
                var mid when 1L * mid * mid <= x => MySqrt(x, mid + 1, right),
                var mid when 1L * mid * mid > x => MySqrt(x, left, mid - 1),
            };
}