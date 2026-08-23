public class Solution
{
    public int LongestSubarray(int[] nums, int k)
    {
        var res = 0;
        var freq = new Dictionary<int, int>();
        var primes = BuildPrimeList(nums.Max());
        var factors = BuildFactorsDict(nums, primes);
        var distinct = 0;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            foreach (var prime in factors[nums[right]])
            {
                freq.TryAdd(prime, 0);

                if (freq[prime]++ == 0)
                    distinct++;
            }

            while (distinct > k)
            {
                foreach (var prime in factors[nums[left]])
                {
                    if (--freq[prime] == 0)
                        --distinct;
                }

                left += 1;
            }

            res = Math.Max(res, right - left + 1);
        }

        return res;
    }

    List<int> BuildPrimeList(int max)
    {
        var primes = new List<int>();
        var arr = new BitArray(max + 1, true);

        for (var i = 2; i <= max; i++)
        {
            if (arr[i])
            {
                primes.Add(i);

                for (var j = 1L * i * i; j <= max; j += i)
                    arr[(int)j] = false;
            }
        }

        return primes;
    }

    Dictionary<int, List<int>> BuildFactorsDict(int[] nums, List<int> primes)
    {
        var factors = new Dictionary<int, List<int>>();

        foreach (var num in nums)
        {
            if (factors.ContainsKey(num))
                continue;

            var list = factors[num] = new();
            var curr = num;

            foreach (var prime in primes)
            {
                if (curr == 1 || prime * prime > curr)
                    break;
                
                while (curr % prime == 0)
                {
                    list.Add(prime);
                    curr /= prime;
                }
            }

            if (curr != 1)
                list.Add(curr);
        }

        return factors;
    }
}