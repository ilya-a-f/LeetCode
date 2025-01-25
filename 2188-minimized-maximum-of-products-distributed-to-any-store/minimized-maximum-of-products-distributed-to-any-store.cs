public class Solution
{
    public int MinimizedMaximum(int n, int[] quantities)
    {
        var left = 1;
        var right = quantities.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var stores = quantities.Sum(q => (q + mid - 1) / mid);

            if (CanDistribute(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CanDistribute(int k)
        {
            var stores = 0;

            foreach (var q in quantities)
            {
                stores += (q + k - 1) / k;

                if (stores > n)
                    return false;
            }

            return true;
        }
    }
}