public class Solution
{
    const int MaxNum = 100;

    public int[] RearrangeArray(int[] nums)
    {
        Span<int> freq = stackalloc int[MaxNum + 1];

        foreach (var num in nums)
            freq[num] += 1;

        var ans = new int[nums.Length];
        
        for (var index = 0; index < nums.Length; )
        for (var i = 0; i < freq.Length; i++)
        {
            if (freq[i] > 0)
            {
                ans[index++] = i;
                freq[i] -= 1;
            }
        }

        return ans;
    }
}