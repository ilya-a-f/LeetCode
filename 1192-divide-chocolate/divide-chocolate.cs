public class Solution
{
    public int MaximizeSweetness(int[] sweetness, int k)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CalcPieces(mid) < k + 1)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return right;

        int CalcPieces(int max)
        {
            var total = 0;
            var pieces = 0;

            foreach (var chunk in sweetness)
            {
                total += chunk;

                if (total >= max)
                {
                    total = 0;
                    pieces += 1;
                }
            }

            return pieces;
        }
    }
}