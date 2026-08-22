public class NumArray
{
    int[] nums;
    int n, numsPerBlock;

    public NumArray(int[] nums)
    {
        this.nums = nums;
        this.n = nums.Length;
        this.numsPerBlock = (int)Math.Sqrt(n);

        for (var index = 0; index < n; index++)
        {
            var block = index / numsPerBlock;
            var blockStart = block * numsPerBlock;
            nums[index] += GetPrefix(blockStart, index - 1);
        }
    }

    public void Update(int index, int val)
    {
        var block = index / numsPerBlock;
        var (blockStart, blockEnd) = GetBlock(block);

        var delta = val
            - GetPrefix(blockStart, index)
            + GetPrefix(blockStart, index - 1);

        while (index <= blockEnd)
            nums[index++] += delta;
    }

    public int SumRange(int left, int right)
    {
        var sum = 0;
        var leftBlock = left / numsPerBlock;
        var rightBlock = right / numsPerBlock;

        for (var block = leftBlock; block <= rightBlock; block++)
        {
            var (blockStart, blockEnd) = GetBlock(block);
            var start = Math.Max(blockStart, left) - 1;
            var end = Math.Min(blockEnd, right);
            sum -= GetPrefix(blockStart, start);
            sum += GetPrefix(blockStart, end);
        }

        return sum;
    }

    int GetPrefix(int blockStart, int index) =>
        index >= blockStart ? nums[index] : 0;

    (int Start, int End) GetBlock(int block)
    {
        var start = block * numsPerBlock;
        var end = start + numsPerBlock - 1;
        return (start, Math.Min(end, n - 1));
    }
}