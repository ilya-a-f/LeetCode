public class Solution
{
    public bool JudgeSquareSum(int c)
    {
        var sqrt = (int)Math.Sqrt(c) + 1;
        
        return
        (
            from a in Enumerable.Range(0, sqrt)
            let b = BinarySearch(0, sqrt, b => 1L * a * a + b * b >= c)
            where a * a + b * b == c
            select new[] { a, b }
        ).Any();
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