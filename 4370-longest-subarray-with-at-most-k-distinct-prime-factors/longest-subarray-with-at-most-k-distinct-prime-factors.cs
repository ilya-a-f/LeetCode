public class Solution
{
    public int LongestSubarray(int[] nums, int k)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();
        var factors = new Dictionary<int, List<int>>();

        foreach (var num in nums)
        {
            if (factors.ContainsKey(num))
                continue;

            var list = factors[num] = new();
            var curr = num;
            
            for (var i = 2; i * i <= curr; i++)
            {
                while (curr % i == 0)
                {
                    list.Add(i);                    
                    curr /= i;
                }
            }

            if (curr != 1)
                list.Add(curr);
        }

        var count = 0;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            foreach (var prime in factors[nums[right]])
            {
                dict.TryAdd(prime, 0);
                
                if (dict[prime]++ == 0)
                    count++;
            }

            while (count > k)
            {
                foreach (var prime in factors[nums[left]])
                {
                    if (--dict[prime] == 0)
                        count--;
                }

                left += 1;
            }

            result = Math.Max(result, right - left + 1);
        }

        return result;
    }
}