public class Solution
{
    public int MaximumCandies(int[] candies, long k)
    {
        var left = 1;
        var right = candies.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckAmount(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckAmount(int amount)
        {
            var children = 0L;

            foreach (var candie in candies)
            {
                children += candie / amount;

                if (children >= k)
                    return true;
            }

            return false;
        }
    }
}