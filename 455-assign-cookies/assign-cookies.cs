public class Solution
{
    public int FindContentChildren(int[] g, int[] s)
    {
        var enum1 = g.OrderBy(g => g).GetEnumerator();
        var enum2 = s.OrderBy(s => s).GetEnumerator();
        var hasNext1 = enum1.MoveNext();
        var hasNext2 = enum2.MoveNext();
        var result = 0;

        while (hasNext1 && hasNext2)
        {
            if (enum1.Current <= enum2.Current)
            {
                result += 1;
                hasNext1 = enum1.MoveNext();
            }
            
            hasNext2 = enum2.MoveNext();
        }

        return result;        
    }
}