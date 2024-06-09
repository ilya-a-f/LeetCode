public class Solution
{
    public int MinimumSize(int[] nums, int maxOperations)
    {
        var left = 1;
        var right = nums.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckPenalty(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CheckPenalty(int penalty)
        {
            //Console.WriteLine($"check penalty={penalty}");
            var ops = 0;

            foreach (var num in nums)
            {
                if (num > penalty)
                {
                    var (div, rem) = int.DivRem(num, penalty);
                    if (rem == 0)
                        ops += div - 1;
                    else
                        ops += div;
                }
            }

            //Console.WriteLine($"result penalty={penalty} ops={ops} {ops <= maxOperations}");
            return ops <= maxOperations;
        }
    }
}