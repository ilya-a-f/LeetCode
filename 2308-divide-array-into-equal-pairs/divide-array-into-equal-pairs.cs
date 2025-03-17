public class Solution
{
    public bool DivideArray(int[] nums)
    {
        var f = 0;
        var x = 0;

        foreach (var num in nums)
        {
            x ^= num;
            f ^= 1 << int.PopCount(num);
        }

        return x == 0 && f == 0;
    }
}