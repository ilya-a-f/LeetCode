public class NumArray
{
    int[] prefixSum;
    int n, numsPerBlock;

    public NumArray(int[] nums)
    {
        this.prefixSum = nums;
        this.n = prefixSum.Length;
        this.numsPerBlock = (int)Math.Sqrt(n);

        for (var i = 0; i < n; i++)
        {
            var block = i / numsPerBlock;
            var blockStart = BlockStart(block);
            prefixSum[i] += GetPrefix(blockStart, i - 1);
        }
    }

    public void Update(int index, int val)
    {
        var block = index / numsPerBlock;
        var blockStart = BlockStart(block);
        var blockEnd = BlockEnd(block);

        val += GetPrefix(blockStart, index - 1);
        val -= GetPrefix(blockStart, index);

        for (; index <= blockEnd; index++)
            prefixSum[index] += val;
    }

    public int SumRange(int left, int right)
    {
        var sum = 0;
        var leftBlock = left / numsPerBlock;
        var rightBlock = right / numsPerBlock;

        for (var block = leftBlock; block <= rightBlock; block++)
        {
            var blockStart = BlockStart(block);
            var blockEnd = BlockEnd(block);

            var start = Math.Max(blockStart, left);
            var end = Math.Min(blockEnd, right);

            sum -= GetPrefix(blockStart, start - 1);
            sum += GetPrefix(blockStart, end);
        }

        return sum;
    }

    int GetPrefix(int blockStart, int index) =>
        index >= blockStart ? prefixSum[index] : 0;

    int BlockStart(int block) => block * numsPerBlock;

    int BlockEnd(int block) => Math.Min(n - 1,
        block * numsPerBlock + numsPerBlock - 1);
}