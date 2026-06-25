public class Solution
{
    public int CountMajoritySubarrays(int[] nums, int target)
    {
        var result = 0;
        var counter = 0;                                   // prefix balance: +1 for target, −1 otherwise
        var lessThan = 0;                                  // # of prior prefix balances strictly < current
        var freq = new Dictionary<int, int> { [0] = 1 };  // frequency of each prefix balance seen so far

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] == target)
            {
                lessThan += freq.GetValueOrDefault(counter); // absorb old-balance count before stepping up
                counter++;
            }
            else
            {
                counter--;
                lessThan -= freq.GetValueOrDefault(counter); // shed new-balance count after stepping down
            }

            result += lessThan;                            // every prior balance < current = valid subarray start

            freq[counter] = freq.GetValueOrDefault(counter) + 1; // register current prefix balance
        }

        return result;
    }
}