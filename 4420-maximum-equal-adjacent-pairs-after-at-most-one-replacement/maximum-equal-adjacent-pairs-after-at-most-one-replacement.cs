using static System.Runtime.InteropServices.CollectionsMarshal;
using static System.Runtime.Intrinsics.X86.Bmi2.X64;

public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var existedPairs = 0;
        var maxCreatedPairs = 0;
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
            var key = GenerateKey(max, min);
            ref var count = ref GetValueRefOrAddDefault(dict, key, out _);
            maxCreatedPairs = Math.Max(count += 1, maxCreatedPairs);
        }

        return existedPairs + maxCreatedPairs;

        ulong GenerateKey(int a, int b)
        {
            ulong maskEvn = 0x5555555555555555UL;
            ulong maskOdd = 0xAAAAAAAAAAAAAAAAUL;

            ulong deposit1 = ParallelBitDeposit((ulong)a, maskEvn);
            ulong deposit2 = ParallelBitDeposit((ulong)b, maskOdd);

            return deposit1 | deposit2;
        }
    }
}