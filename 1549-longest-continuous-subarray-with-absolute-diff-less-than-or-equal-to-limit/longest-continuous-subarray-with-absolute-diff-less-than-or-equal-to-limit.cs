public class Solution
{
    public int LongestSubarray(int[] nums, int limit)
    {
        //Console.WriteLine(CheckLength(3));
        //return 0;
        
        var left = 1;
        var right = nums.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;
        

        bool CheckLength(int len)
        {
            var set = new SortedSet<int>();
            var dict = new Dictionary<int, int>();

            for (var i = 0; i < nums.Length; i++)
            {
                //Console.WriteLine($"i={i} nums[i]={nums[i]}");
                if (!dict.TryGetValue(nums[i], out var count))
                {
                    dict[nums[i]] = 1;
                    set.Add(nums[i]);
                }
                else
                    dict[nums[i]] = count + 1;

                //Console.WriteLine(string.Join(", ", dict.Select(kv => $"({kv.Key}={kv.Value})")));

                if (i - len >= 0 && --dict[nums[i - len]] == 0)
                {
                    set.Remove(nums[i - len]);
                    dict.Remove(nums[i - len]);
                }

                //Console.WriteLine(string.Join(", ", dict.Select(kv => $"({kv.Key}={kv.Value})")));
                //Console.WriteLine($"max={set.Max} min={set.Min}");

                if (i >= len - 1 && set.Max - set.Min <= limit)
                    return true;
            }

            return false;
        }
    }
}