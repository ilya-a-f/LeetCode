public class Solution
{
    public bool IsTrionic(int[] nums)
    {
        var n = nums.Length;
        var p = EatIncreasing(0);
        var q = EatDecreasing(p);
        var x = EatIncreasing(q);

        return 0 < p && p < q && q < n - 1 && x == n - 1;

        int EatIncreasing(int i)
        {
            while (i + 1 < nums.Length && nums[i + 1] > nums[i])
                i += 1;

            return i;
        }

        int EatDecreasing(int i)
        {
            while (i + 1 < nums.Length && nums[i + 1] < nums[i])
                i += 1;

            return i;
        }
    }
}