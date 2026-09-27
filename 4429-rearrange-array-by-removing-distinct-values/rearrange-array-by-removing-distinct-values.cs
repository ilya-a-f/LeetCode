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
            foreach (var key in freq.Keys.Order())
            {
                ans.Add(key);

                if (--freq[key] == 0)
                    freq.Remove(key);
            }
        }

        return ans.ToArray();
    }
}