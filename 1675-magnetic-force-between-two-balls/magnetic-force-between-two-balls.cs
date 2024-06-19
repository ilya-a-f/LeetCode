public class Solution
{
    public int MaxDistance(int[] position, int m)
    {
        Array.Sort(position);

        var left = 0;
        var right = position[^1] - position[0];

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckDistancePossible(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckDistancePossible(int distance)
        {
            var count = 0;
            var prev = int.MinValue;

            foreach (var pos in position)
            {
                if (prev + distance <= pos)
                {
                    prev = pos;
                    count += 1;
                }

                if (count >= m)
                    return true;
            }

            return false;
        }
    }
}