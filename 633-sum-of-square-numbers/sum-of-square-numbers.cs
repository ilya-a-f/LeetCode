public class Solution
{
    public bool JudgeSquareSum(int c)
    {
        var sqrt = (int)Math.Sqrt(c);

        for (var a = 0; a <= sqrt; a++)
        {
            var b = BinarySearch(0, sqrt, b => 1L * a * a + b * b >= c);

            if (a * a + b * b == c)
                return true;
        }

        return false;
    }

    public int BinarySearch(int left, int right, Predicate<int> predicate)
    {
        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;
    }
}