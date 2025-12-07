public class Solution
{
    public int[] SortByReflection(int[] nums) =>
        nums.OrderBy(num => (BinaryReflection(num), num)).ToArray();

    public int BinaryReflection(int num)
    {
        var binRef = 0;

        for (; num > 0; num >>= 1)
            binRef = (binRef << 1) | (num & 1);
        
        return binRef;
    }
}