public class Solution
{
    public long TripletCount(int[] a, int[] b, int[] c)
    {
        var resOdd = 0L;
        var resEven = 1L;

        foreach (var arr in new[] { a, b, c })
        {
            var curOdd = 0L;
            var curEven = 0L;

            foreach (var num in arr)
            {
                var bitCount = int.PopCount(num);
                var isEven = int.IsEvenInteger(bitCount);
                (isEven ? ref curOdd : ref curEven) += resOdd;
                (isEven ? ref curEven : ref curOdd) += resEven;
            }

            resOdd = curOdd;
            resEven = curEven;
        }

        return resEven;
    }
}