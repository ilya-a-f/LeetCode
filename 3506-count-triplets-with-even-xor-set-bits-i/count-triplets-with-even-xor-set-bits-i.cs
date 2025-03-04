public class Solution
{
    public int TripletCount(params int[][] arrs)
    {
        var odd = 0;
        var even = 1;

        foreach (var arr in arrs)
        {
            var a_odd = CountOddPopCount(arr);
            var a_even = arr.Length - a_odd;
            (odd, even) = (odd * a_even + even * a_odd, odd * a_odd + even * a_even);
        }

        return even;        

        int CountOddPopCount(int[] nums)
        {
            var res = 0;

            foreach (var num in nums)
                res += int.PopCount(num) & 1;

            return res;
        }
    }
}