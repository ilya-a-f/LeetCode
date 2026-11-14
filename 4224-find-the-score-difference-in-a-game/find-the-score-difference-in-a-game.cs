public class Solution
{
    public int ScoreDifference(int[] nums)
    {
        var (scoreDifference, active) = (0, +1);

        for (var i = 0; i < nums.Length; i++)
        {
            active *= nums[i] % 2 != 0 ? -1 : +1;
            active *= (i + 1) % 6 == 0 ? -1 : +1;
            scoreDifference += active * nums[i];
        }

        return scoreDifference;
    }
}