public class SparseVector
{
    List<(int Idx, int Num)> elems = new();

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
        int i = 0, j = 0, p = 0;

        while (i < this.elems.Count && j < that.elems.Count)
        {
            if (this.elems[i].Idx == that.elems[j].Idx)
                p += this.elems[i++].Num * that.elems[j++].Num;
            else if (this.elems[i].Idx < that.elems[j].Idx)
                i += 1;
            else if (this.elems[i].Idx > that.elems[j].Idx)
                j += 1;
        }

        return p;
    }
}