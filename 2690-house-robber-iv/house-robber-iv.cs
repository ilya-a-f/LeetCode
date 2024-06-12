public class Solution
{
    public int MinCapability(int[] nums, int k)
    {
        var left = nums.Min();
        var right = nums.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckCapability(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CheckCapability(int capability)
        {
            var count = 0;
            var taken = false;

            //Console.WriteLine($"checking {capability}");

            foreach (var num in nums)
            {
                if (!taken && num <= capability)
                {
                    //Console.WriteLine($"take {num}");
                    taken = true;
                    if ((count += 1) >= k)
                    {
                        //Console.WriteLine("OK");
                        return true;
                    }
                }
                else
                {
                    taken = false;
                }
            }

            //Console.WriteLine("NOT OK");
            return false;
        }
    }
}