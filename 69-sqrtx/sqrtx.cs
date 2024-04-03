public class Solution
{
    public int MySqrt(int x, long left = 0, long right = int.MaxValue) =>
        left == right ?
            (int)right - 1 :
            (left + (right - left) / 2) switch
            {
                var mid when mid * mid <= x => MySqrt(x, mid + 1, right),
                var mid when mid * mid > x => MySqrt(x, left, mid),
            };
}