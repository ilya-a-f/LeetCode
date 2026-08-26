public class Solution
{
    public IList<int> CountSmaller(int[] nums)
    {
        var mapping = new Dictionary<int, int>();

        foreach (var num in nums.Order())
        {
            if (!mapping.ContainsKey(num))
                mapping[num] = mapping.Count + 1;
        }

        var n = nums.Length;
        var count = mapping.Count;
        var prefixSum = new int[count + 1];
        var result = new int[n];

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            result[i] = Count(nums[i]);
            Append(nums[i]);
        }

        return result;

        void Append(int value)
        {
            var mapped = mapping[value];

            for (var i = mapped; i < count; i += i & -i)
                prefixSum[i] += 1;
        }

        int Count(int limit)
        {
            var mapped = mapping.GetValueOrDefault(limit) - 1;
            var count = 0;
            if (mapped == 0)
                return 0;

            for (var i = mapped; i > 0; i -= i & -i)
                count += prefixSum[i];
            
            return count;
        }
    }
}