public class Solution
{
    public int MinimizedMaximum(int n, int[] quantities)
    {
        var left = 1;
        var right = quantities.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var needStores = quantities.Sum(q => (q + mid - 1) / mid);

            if (needStores > n)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}