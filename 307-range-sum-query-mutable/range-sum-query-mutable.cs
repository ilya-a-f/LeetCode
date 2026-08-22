public class NumArray
{
    int[] nums;
    int n, numsPerBlock;
    int[] blockStartArr, blockEndArr; // precomputed block boundaries to avoid repeated division/Math.Min calls

    public NumArray(int[] nums)
    {
        this.nums = nums;
        this.n = nums.Length;
        this.numsPerBlock = (int)Math.Sqrt(n);

        var blockCount = (n + numsPerBlock - 1) / numsPerBlock; // total number of blocks, computed once
        blockStartArr = new int[blockCount];
        blockEndArr = new int[blockCount];
        for (var b = 0; b < blockCount; b++)
        {
            blockStartArr[b] = b * numsPerBlock;
            blockEndArr[b] = Math.Min(blockStartArr[b] + numsPerBlock - 1, n - 1);
        }

        for (var i = 0; i < n; i++)
        {
            var block = i / numsPerBlock;
            var blockStart = blockStartArr[block]; // O(1) array lookup instead of recomputation
            nums[i] += GetPrefix(blockStart, i - 1);
        }
    }

    public void Update(int index, int val)
    {
        var block = index / numsPerBlock;
        var blockStart = blockStartArr[block]; // avoids re-deriving via GetBlock() each call
        var blockEnd = blockEndArr[block];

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
            var blockStart = blockStartArr[block]; // O(1) lookup vs. recomputing per iteration
            var blockEnd = blockEndArr[block];
            var start = Math.Max(blockStart, left) - 1;
            var end = Math.Min(blockEnd, right);
            sum -= GetPrefix(blockStart, start);
            sum += GetPrefix(blockStart, end);
        }

        return sum;
    }

    int GetPrefix(int blockStart, int index) =>
        index >= blockStart ? nums[index] : 0;
}