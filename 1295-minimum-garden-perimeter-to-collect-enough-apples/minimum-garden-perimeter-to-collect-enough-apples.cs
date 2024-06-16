public class Solution
{
    public long MinimumPerimeter(long neededApples)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckSide(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return 4L * left;

        bool CheckSide(int side)
        {
            var total = 0L;
            var half = side / 2;

            for (var i = 1; i <= half; i++)
            {
        	    total += (2L * i + half) * (half + 1) / 2;

                if (4 * total >= neededApples)
                    return true;
            }

            return false;
        }
    }
}