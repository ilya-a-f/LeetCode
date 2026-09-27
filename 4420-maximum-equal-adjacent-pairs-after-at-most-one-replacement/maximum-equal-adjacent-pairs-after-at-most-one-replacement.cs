using static System.Runtime.Intrinsics.X86.Bmi2.X64;
using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var existedPairs = 0;
        var maxCreatedPairs = 0;
        var seed = Random.Shared.NextInt64();
        var dict = new Dictionary<ulong, int>();

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
            {
                existedPairs += 1;
                continue;
            }

            var max = Math.Max(nums[i], nums[i - 1]);
            var min = Math.Min(nums[i], nums[i - 1]);
            var key = GenerateKey(max, min, seed);
            ref var count = ref GetValueRefOrAddDefault(dict, key, out _);
            maxCreatedPairs = Math.Max(count += 1, maxCreatedPairs);
        }

        return existedPairs + maxCreatedPairs;

        static ulong GenerateKey(int a, int b, long seed)
        {
            var maskEvn = 0x5555555555555555UL;
            var maskOdd = 0xAAAAAAAAAAAAAAAAUL;

            var deposit1 = ParallelBitDeposit((ulong)a, maskEvn);
            var deposit2 = ParallelBitDeposit((ulong)b, maskOdd);

            return (ulong)seed ^ (deposit1 | deposit2);
        }
    }
}