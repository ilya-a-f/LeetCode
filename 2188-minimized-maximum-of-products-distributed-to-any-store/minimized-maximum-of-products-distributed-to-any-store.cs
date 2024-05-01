public class Solution
{
    public int MinimizedMaximum(int n, int[] quantities)
    {
        var left = 1;
        var right = quantities.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CanDistribute(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CanDistribute(int x)
        {
            var result = 0;

            foreach (var quantity in quantities)
                result += (quantity + x - 1) / x;

            return result <= n;
        }
    }
}