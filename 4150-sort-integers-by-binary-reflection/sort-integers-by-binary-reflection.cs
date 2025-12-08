public class Solution
{
    public int[] SortByReflection(int[] nums)
    {
        var getKey = static (int num) =>
            (BinaryReflection(num), num);

        return nums.OrderBy(getKey).ToArray();
    }

    public static int BinaryReflection(int num)
    {
        var binRef = 0;

        for (var tmp = num; tmp > 0; tmp >>= 1)
            binRef = (binRef << 1) | (tmp & 1);

        return binRef;
    }
}