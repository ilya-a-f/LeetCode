public class Solution
{
    public int MaximizeSweetness(int[] chunks, int k)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckSweetness(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return right;

        bool CheckSweetness(int sweetness)
        {
            var count = 0;
            var current = 0;

            foreach (var chunk in chunks)
            {
                current += chunk;

                if (current >= sweetness)
                {
                    current = 0;

                    if (++count > k)
                        return false;
                }
            }

            return true;
        }
    }
}