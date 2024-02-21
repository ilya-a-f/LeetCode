public class Solution
{
    public int[] SingleNumber(int[] nums)
    {
        var xor = nums.Aggregate((acc, num) => acc ^ num);

        var num1 = nums
            .Where(num => (num & xor & -xor) == 0)
            .Aggregate((acc, num) => acc ^ num);

        return [num1, num1 ^ xor];
    }
}