public class Solution
{
    public int[] RearrangeArray(int[] nums)
    {
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;
        
        var ans = new List<int>();

        while (freq.Count > 0)
        {
            var keys = freq.Keys.Order().ToList();

            foreach (var key in keys)
            {
                ans.Add(key);

                if (--freq[key] == 0)
                    freq.Remove(key);
            }
        }

        return ans.ToArray();
    }
}