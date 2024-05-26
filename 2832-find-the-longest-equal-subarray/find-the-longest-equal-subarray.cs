public class Solution
{
    public int LongestEqualSubarray(IList<int> nums, int k)
    {
        var left = 0;
        var right = nums.Count;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var res = TryLength(mid, out _);
            //Console.WriteLine($"Result for {mid} res = {res}");
            if (!res)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return right;

        bool TryLength(int length, out int max)
        {
            //Console.WriteLine($"length = {length}");
            max = int.MinValue;
            var freq = new Dictionary<int, int>();

            for (var i = 0; i < nums.Count; i++)
            {
                //Console.WriteLine($"i={i} num={nums[i]}");
                freq.TryAdd(nums[i], 0);
                freq[nums[i]] += 1;
                //Console.WriteLine($"freq[{nums[i]}]={freq[nums[i]]}");

                if (i - length - k >= 0)
                {
                    freq[nums[i - length - k]] -= 1;
                    //Console.WriteLine($"Deleting at {i - length} value {nums[i - length]} freq = {freq[nums[i - length]]}");
                }

                max = Math.Max(max, freq[nums[i]]);
                //Console.WriteLine("max=" + max);

                if (max >= length)
                    return true;

            }

            return false;
        }
    }
}