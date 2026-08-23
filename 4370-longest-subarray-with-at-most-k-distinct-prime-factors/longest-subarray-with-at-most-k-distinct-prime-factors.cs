public class Solution
{
    public int LongestSubarray(int[] nums, int k)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            foreach (var prime in PrimeFactors(nums[right]))
                dict[prime] = dict.GetValueOrDefault(prime) + 1;

            while (dict.Count > k)
            {
                foreach (var prime in PrimeFactors(nums[left]))
                {
                    if (--dict[prime] == 0)
                        dict.Remove(prime);
                }

                left += 1;
            }

            result = Math.Max(result, right - left + 1);
        }

        return result;

        IEnumerable<int> PrimeFactors(int num)
        {
            for (var i = 2; i * i <= num; i++)
            {
                while (num % i == 0)
                {
                    yield return i;
                    num /= i;
                }
            }

            if (num != 1)
                yield return num;
        }
    }
}