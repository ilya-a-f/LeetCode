public class Solution
{
    public int[] SingleNumber(int[] nums)
    {
        var xor = nums.Aggregate((acc, num) => acc ^ num);

        return nums
            .GroupBy(num => num & xor & -xor)
            .Select(g => g.Aggregate((acc, num) => acc ^ num))
            .ToArray();
    }
}