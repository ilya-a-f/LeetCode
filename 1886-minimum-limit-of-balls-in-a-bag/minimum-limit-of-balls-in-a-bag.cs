public class Solution
{
    public int MinimumSize(int[] nums, int maxOperations)
    {
        var left = 1;
        var right = nums.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckSize(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        bool CheckSize(int size)
        {
            var ops = 0;

            foreach (var num in nums)
            {
                if (num > size)
                    ops += (num + size - 1) / size - 1;
                
                if (ops > maxOperations)
                    break;
            }

            return ops <= maxOperations;
        }
    }
}