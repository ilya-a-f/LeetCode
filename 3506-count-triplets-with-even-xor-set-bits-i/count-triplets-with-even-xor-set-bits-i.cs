public class Solution
{
    public int TripletCount(int[] a, int[] b, int[] c)
    {
        var a_odd = CountOddPopCount(a);
        var b_odd = CountOddPopCount(b);
        var c_odd = CountOddPopCount(c);

        var a_even = a.Length - a_odd;
        var b_even = b.Length - b_odd;
        var c_even = c.Length - c_odd;

        return a_even * b_even * c_even +
               a_even * b_odd * c_odd +
               a_odd * b_even * c_odd +
               a_odd * b_odd * c_even;

        int CountOddPopCount(int[] nums)
        {
            var res = 0;

            foreach (var num in nums)
                res += int.PopCount(num) & 1;

            return res;
        }
    }
}