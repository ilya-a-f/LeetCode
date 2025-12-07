public class Solution
{
    public int[] SortByReflection(int[] nums) =>
        [..nums.Order().OrderBy(BinaryReflection)];

    public int BinaryReflection(int num)
    {
        var binRef = 0;

        for (var tmp = num; tmp > 0; tmp >>= 1)
            binRef = (binRef << 1) | (tmp & 1);

        return binRef;
    }
}