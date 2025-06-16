public class SparseVector
{
    readonly List<(int Idx, int Num)> elems = new();

    public SparseVector(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0)
                elems.Add((i, nums[i]));
        }
    }

    public int DotProduct(SparseVector that)
    {
        var (i, j, r) = (0, 0, 0);

        while (i < this.elems.Count && j < that.elems.Count)
        {
            var _ = (this.elems[i].Idx - that.elems[j].Idx) switch
            {
                  0 => r += this.elems[i++].Num * that.elems[j++].Num,
                < 0 => i += 1,
                > 0 => j += 1,
            };
        }

        return r;
    }
}