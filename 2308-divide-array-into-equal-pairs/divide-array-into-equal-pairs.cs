public class Solution
{
    public bool DivideArray(int[] nums)
    {
        var xor = 0;

        foreach (var num in nums)
        {
            xor ^= num >> int.PopCount(num);
            xor ^= num << int.PopCount(num);
        }

        return xor == 0;
    }
}