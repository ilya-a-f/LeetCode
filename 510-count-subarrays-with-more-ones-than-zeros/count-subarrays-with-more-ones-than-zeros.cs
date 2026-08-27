public class Solution
{
    public int SubarraysWithMoreOnesThanZeroes(int[] nums)
    {
        var sum = 0;
        var result = 0;
        var (tree, offset) = BuildTree();
        Increase(offset);

        foreach (var num in nums)
        {
            sum += num == 1 ? +1 : -1;
            result += Query(sum + offset - 1);
            result %= 1_000_000_007;
            Increase(sum + offset);
        }

        return result;

        void Increase(int index)
        {
            for (var i = index; i < tree.Length; i += i & -i)
                tree[i]++;
        }

        int Query(int index)
        {
            var sum = 0;

            for (var i = index; i > 0; i -= i & -i)
                sum += tree[i];

            return sum;
        }

        (int[] tree, int offset) BuildTree()
        {
            var max = 0;
            var min = 0;
            var sum = 0;

            foreach (var num in nums)
            {
                sum += num == 1 ? +1 : -1;
                max = Math.Max(max, sum);
                min = Math.Min(min, sum);
            }

            var offset = Math.Abs(min) + 1;
            var tree = new int[max + offset + 1];
            return (tree, offset);
        }
    }
}