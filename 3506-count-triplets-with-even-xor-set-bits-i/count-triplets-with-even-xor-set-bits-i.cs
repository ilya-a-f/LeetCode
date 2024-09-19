public class Solution
{
    public int TripletCount(int[] a, int[] b, int[] c)
    {
        var result = 0;

        for (var i = 0; i < a.Length; i++)
        for (var j = 0; j < b.Length; j++)
        for (var k = 0; k < c.Length; k++)
        {
            var xor = a[i] ^ b[j] ^ c[k];
            var cnt = int.PopCount(xor);
            if (int.IsEvenInteger(cnt))
                result += 1;
        }

        return result;
    }
}