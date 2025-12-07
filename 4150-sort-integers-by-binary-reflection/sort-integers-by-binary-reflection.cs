public class Solution
{
    public int[] SortByReflection(int[] nums) =>
        nums.OrderBy(GetKey).ToArray();

    public (int, int) GetKey(int num) =>
        (BinaryReflection(num), num);

    public int BinaryReflection(int num)
    {
        var binRef = 0;

        for (var tmp = num; tmp > 0; tmp >>= 1)
            binRef = (binRef << 1) | (tmp & 1);

        return binRef;
    }
}