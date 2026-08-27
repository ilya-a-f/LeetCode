public class Solution
{
    public int SubarraysWithMoreOnesThanZeroes(int[] nums)
    {
        var diff = 0;
        var result = 0;
        var (tree, offset) = BuildTree();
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

        (int[] tree, int offset) BuildTree()
        {
            int max = 0, min = 0, diff = 0;

            foreach (var num in nums)
            {
                diff += num == 1 ? 1 : -1;
                max = Math.Max(max, diff);
                min = Math.Min(min, diff);
            }

            var offset = Math.Abs(min) + 1;
            var tree = new int[max + offset + 1];
            return (tree, offset);
        }
    }
}