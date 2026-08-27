public class Solution
{
    public int SubarraysWithMoreOnesThanZeroes(int[] nums)
    {
        var diff = 0;
        var result = 0;
        var offset = CalcOffset();
        var tree = new int[nums.Length + 1];

        Increase(offset);

        foreach (var num in nums)
        {
            diff += num == 1 ? 1 : -1;
            Increase(diff + offset);

            var index = diff + offset - 1;
            result += PrefixSum(index);
            result %= 1_000_000_007;
        }

        return result;

        void Increase(int index)
        {
            for (var i = index; i < tree.Length; i += i & -i)
                tree[i]++;
        }

        int PrefixSum(int index)
        {
            var sum = 0;

            for (var i = index; i > 0; i -= i & -i)
                sum += tree[i];

            return sum;
        }

        int CalcOffset()
        {
            int max = 0, min = 0, diff = 0;

            foreach (var num in nums)
            {
                diff += num == 1 ? 1 : -1;
                max = Math.Max(max, diff);
                min = Math.Min(min, diff);
            }

            return Math.Abs(min) + 1;
        }
    }
}