public class Solution {
    public int[] SingleNumber(int[] nums)
    {
        var xor = nums.Aggregate((acc, num) => acc ^ num);
        var i = int.TrailingZeroCount(xor);

        var num1 = nums.Where(num => ((num >> i) & 1) == 0).Aggregate(0, (acc, num) => acc ^ num);
        var num2 = nums.Where(num => ((num >> i) & 1) == 1).Aggregate(0, (acc, num) => acc ^ num);
        return [num1, num2];

    }
}