public class SparseVector
{
    List<(int Index, int Num)> elems = new();
    
    public SparseVector(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
            if (nums[i] != 0)
                elems.Add((i, nums[i]));        
    }
    
    public int DotProduct(SparseVector that)
    {
        var i = 0;
        var j = 0;
        var product = 0;

        while (i < this.elems.Count && j < that.elems.Count)
        {
            if (this.elems[i].Index < that.elems[j].Index)
                i += 1;
            else if (this.elems[i].Index > that.elems[j].Index)
                j += 1;
            else
                product += this.elems[i++].Num * that.elems[j++].Num;
        }

        return product;
        
    }
}