public class Solution
{
    enum Triangle { none, equilateral, isosceles, scalene };

    public string TriangleType(int[] nums)
    {
        if (nums[0] + nums[1] + nums[2] <=
            2 * Math.Max(nums[0], Math.Max(nums[1], nums[2])))
            return nameof(Triangle.none);

        if (nums[0] == nums[1] && nums[1] == nums[2])
            return nameof(Triangle.equilateral);

        if (nums[0] == nums[1] || nums[1] == nums[2] || nums[0] == nums[2])
            return nameof(Triangle.isosceles);
        
        return nameof(Triangle.scalene);
    }
}