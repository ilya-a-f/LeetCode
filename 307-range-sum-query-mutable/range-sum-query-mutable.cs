public class NumArray
{
    int[] nums;
    int n, numsPerBlock;

    public NumArray(int[] nums)
    {
        this.nums = nums;
        this.n = nums.Length;
        this.numsPerBlock = (int)Math.Sqrt(n);

        for (var i = 0; i < n; i++)
        {
            var block = i / numsPerBlock;
            var (blockStart, _) = GetBlock(block);
            nums[i] += GetPrefix(blockStart, i - 1);
        }
    }

    public void Update(int index, int val)
    {
        var block = index / numsPerBlock;
        var (blockStart, blockEnd) = GetBlock(block);

        var delta = val
            - GetPrefix(blockStart, index)
            + GetPrefix(blockStart, index - 1);

        for (var i = index; i <= blockEnd; i++)
            nums[i] += delta;
    }

    public int SumRange(int left, int right)
    {
        var sum = 0;
        var leftBlock = left / numsPerBlock;
        var rightBlock = right / numsPerBlock;

        for (var block = leftBlock; block <= rightBlock; block++)
        {
            var (blockStart, blockEnd) = GetBlock(block);
            var start = Math.Max(blockStart, left);
            var end = Math.Min(blockEnd, right);

            sum += GetPrefix(blockStart, end);
            sum -= GetPrefix(blockStart, start - 1);
        }

        return sum;
    }

    int GetPrefix(int blockStart, int index) =>
        index >= blockStart ? nums[index] : 0;

    (int Start, int End) GetBlock(int block)
    {
        var blockStart = block * numsPerBlock;
        var blockEnd = blockStart + numsPerBlock - 1;
        return (blockStart, Math.Min(blockEnd, n - 1));
    }
}