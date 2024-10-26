public class Solution
{
    public int MaximizeSweetness(int[] sweetness, int k)
    {
        var left = 0;
        var right = sweetness.Sum();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckMaxSweetness(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        Console.WriteLine(CheckMaxSweetness(3));

        return right;

        bool CheckMaxSweetness(int max)
        {
            var pieces = 0;
            var current = 0;

            foreach (var chunk in sweetness)
            {
                current += chunk;
                if (current >= max)
                {
                    current = 0;
                    if (++pieces >= k + 1)
                        return false;
                }
            }

            return true;
        }
    }
}