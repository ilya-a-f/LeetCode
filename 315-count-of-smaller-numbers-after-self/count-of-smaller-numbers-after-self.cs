public class Solution
{
    public IList<int> CountSmaller(int[] nums)
    {
        var mapping = CalculateMapping();
        var counts = new int[nums.Length];
        var freqSum = new int[mapping.Count];

        for (var i = 1; i <= nums.Length; i++)
        {
            var mapped = mapping[nums[^i]];
            counts[^i] = Count(mapped - 1);
            Increment(mapped);
        }

        return counts;

        void Increment(int val)
        {
            for (var i = val; i < freqSum.Length; i += i & -i)
                freqSum[i] += 1;
        }

        int Count(int val)
        {
            var count = 0;

            for (var i = val; i > 0; i -= i & -i)
                count += freqSum[i];

            return count;
        }

        Dictionary<int, int> CalculateMapping()
        {
            var mapping = new Dictionary<int, int>();
            mapping.Add(int.MinValue, 0);

            foreach (var num in nums.Order())
            {
                if (!mapping.ContainsKey(num))
                    mapping[num] = mapping.Count;
            }

            return mapping;
        }
    }
}