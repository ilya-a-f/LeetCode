public class Solution
{
    public long TripletCount(int[] a, int[] b, int[] c)
    {
        var total = (odd: 0L, even: 1L);

        foreach (var nums in new[] { a, b, c })
        {
            var curr = (odd: 0L, even: 0L);

            foreach (var num in nums)
            {
                var bitCount = int.PopCount(num);
                var isEven = int.IsEvenInteger(bitCount);
                (isEven ? ref curr.odd : ref curr.even) += total.odd;
                (isEven ? ref curr.even : ref curr.odd) += total.even;
            }

            total = curr;
        }

        return total.even;
    }
}