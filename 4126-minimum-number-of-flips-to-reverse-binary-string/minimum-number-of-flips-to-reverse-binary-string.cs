public class Solution
{
    public int MinimumFlips(int n)
    {
        var reversed = 0;
        for (var temp = n; temp > 0; temp /= 2)
        {
            reversed = reversed << 1 | temp & 1;
        }
        
        return int.PopCount(n ^ reversed);
    }
}