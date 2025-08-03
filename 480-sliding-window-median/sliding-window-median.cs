public class Solution
{
    public double[] MedianSlidingWindow(int[] nums, int k)
    {
        var top = new Reservoir();
        var bot = new Reservoir();
        var res = new List<double>();

        for (var i = 0; i < nums.Length; i++)
        {
            top.Add(nums[i]);
            if (top.Count > k / 2)
            {
                var min = top.Min;
                top.Remove(min);
                bot.Add(min);
            }

            if (i - k + 1 >= 0)
            {
                var med = int.IsEvenInteger(k) ? (top.Min + bot.Max) / 2 : bot.Max;
                res.Add(med);

                var remove = nums[i - k + 1];

                if (remove <= med)
                    bot.Remove(remove);
                else
                {
                    var max = bot.Max;
                    top.Remove(remove);
                    bot.Remove(max);
                    top.Add(max);
                }
            }
        }

        return res.ToArray();
    }

    public class Reservoir
    {
        SortedSet<double> set = new();
        Dictionary<double, int> dict = new();

        public int  Count { get; private set; }
        public double Max { get; private set; }
        public double Min { get; private set; }

        public void Add(double val)
        {
            if (!dict.TryAdd(val, 1))
                dict[val] += 1;
            else
                set.Add(val);

            Max = set.Max;
            Min = set.Min;
            Count += 1;
        }

        public void Remove(double val)
        {
            if (--dict[val] == 0)
            {
                dict.Remove(val);
                set.Remove(val);
            }

            Max = set.Max;
            Min = set.Min;
            Count -= 1;
        }
    }
}