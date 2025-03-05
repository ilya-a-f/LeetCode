public class Solution
{
    public int TripletCount(int[] a, int[] b, int[] c)
    {
        var total = (odd: 0, even: 1);

        foreach (var nums in new[] { a, b, c })
        {
            var curr = (odd: 0, even: 0);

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