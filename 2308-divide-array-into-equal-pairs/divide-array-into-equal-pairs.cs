public class Solution
{
    public bool DivideArray(int[] nums)
    {
        var cnt = 0;
        var xor = 0;

        foreach (var num in nums)
        {
            xor ^= num;
            cnt ^= 1 << int.PopCount(num);
        }

        return xor == 0 && cnt == 0;
    }
}