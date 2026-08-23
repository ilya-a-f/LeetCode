public class Solution
{
    public int LongestSubarray(int[] nums, int k)
    {
        var freq = new Dictionary<int, int>();
        var factors = BuildFactorsDict(nums);
        int result = 0, distinctPrimes = 0;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            foreach (var prime in factors[nums[right]])
            {
                freq.TryAdd(prime, 0);

                if (freq[prime]++ == 0)
                    distinctPrimes++;
            }

            while (distinctPrimes > k)
            {
                foreach (var prime in factors[nums[left]])
                {
                    if (--freq[prime] == 0)
                        --distinctPrimes;
                }

                left += 1;
            }

            result = Math.Max(result, right - left + 1);
        }

        return result;
    }

    Dictionary<int, List<int>> BuildFactorsDict(int[] nums)
    {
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

        return factors;
    }
}