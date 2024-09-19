public class Solution
{
    public int TripletCount(int[] a, int[] b, int[] c)
    {
        var result = a.Length * b.Length * c.Length;

        foreach (var x in a)
        foreach (var y in b)
        foreach (var z in c)
            result -= int.PopCount(x ^ y ^ z) & 1;

        return result;
    }
}