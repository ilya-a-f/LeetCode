public class Solution
{
    enum Triangle { none, equilateral, isosceles, scalene };

    public string TriangleType(int[] nums)
    {
        var max = Math.Max(nums[0], Math.Max(nums[1], nums[2]));
        var min = Math.Min(nums[0], Math.Min(nums[1], nums[2]));
        var mid = nums[0] + nums[1] + nums[2] - max - min;

        var type = (min, min, max) switch
        {
            _ when (min +  mid <= max)        => Triangle.none,
            _ when (min == mid && mid == max) => Triangle.equilateral,
            _ when (min == mid || mid == max) => Triangle.isosceles,
            _                                 => Triangle.scalene,
        };

        return type.ToString();
    }
}