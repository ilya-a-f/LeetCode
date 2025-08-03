public class Solution
{
    public double[] MedianSlidingWindow(int[] nums, int k)
    {
        var result = new double[nums.Length - k + 1];
        var top = new Reservoir();
        var bot = new Reservoir();

        for (var i = 0; i < nums.Length; i++)
        {
            // expand window
            top.Add(nums[i]);
            if (top.Count > k / 2)
            {
                var min = top.Min;
                top.Remove(min);
                bot.Add(min);
            }

            if (i - k + 1 >= 0)
            {
                // build result
                result[i - k + 1] = int.IsEvenInteger(k) ?
                    top.Min / 2d + bot.Max / 2d : bot.Max;

                // shrink window
                if (!bot.Remove(nums[i - k + 1]))
                {
                    top.Remove(nums[i - k + 1]);
                    var max = bot.Max;
                    bot.Remove(max);
                    top.Add(max);
                }
            }
        }

        return result;
    }

    public class Reservoir
    {
        SortedSet<int> set = new();
        Dictionary<int, int> dict = new();

        public int Min { get; private set; }
        public int Max { get; private set; }
        public int Count { get; private set; }

        public void Add(int val)
        {
            if (!dict.TryAdd(val, 1))
                dict[val] += 1;
            else
                set.Add(val);

            Count += 1;
            Max = set.Max;
            Min = set.Min;
        }

        public bool Remove(int val)
        {
            if (!dict.TryGetValue(val, out var count))
                return false;

            if (--count != 0)
            {
                dict[val] = count;
            }
            else
            {
                dict.Remove(val);
                set.Remove(val);
            }

            Count -= 1;
            Max = set.Max;
            Min = set.Min;
            return true;
        }
    }
}