public class Solution
{
    public int[] RearrangeArray(int[] nums)
    {
        var freq = new Dictionary<int, int>();
        var keys = new SortedSet<int>();

        foreach (var num in nums)
        {
            keys.Add(num);
            freq[num] = freq.GetValueOrDefault(num) + 1;
        }
        
        var ans = new List<int>();

        while (keys.Count > 0)
        {
            foreach (var key in keys.ToList())
            {
                ans.Add(key);

                if (--freq[key] == 0)
                {
                    freq.Remove(key);
                    keys.Remove(key);
                }
            }
        }

        return ans.ToArray();
    }
}