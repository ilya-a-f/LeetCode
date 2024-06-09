public class Solution
{
    public int MinimumSize(int[] nums, int maxOperations)
    {
        var left = 1;
        var right = int.MinValue;

        foreach (var num in nums)
            right = Math.Max(right, num);

        while (left <= right)
        {
            var ops = 0;
            var size = left + (right - left) / 2;

            foreach (var num in nums)
                if ((ops += (num - 1) / size) > maxOperations)
                    break;

            if (ops <= maxOperations)
                right = size - 1;
            else
                left = size + 1;
        }

        return left;
    }
}