public class Solution
{
    public int TripletCount(int[] a, int[] b, int[] c)
    {
        var a_odd = a.Sum(n => int.PopCount(n) & 1);
        var b_odd = b.Sum(n => int.PopCount(n) & 1);
        var c_odd = c.Sum(n => int.PopCount(n) & 1);

        var a_even = a.Length - a_odd;
        var b_even = b.Length - b_odd;
        var c_even = c.Length - c_odd;

        return a_even * b_even * c_even +
               a_even * b_odd * c_odd +
               a_odd * b_even * c_odd +
               a_odd * b_odd * c_even;
    }
}