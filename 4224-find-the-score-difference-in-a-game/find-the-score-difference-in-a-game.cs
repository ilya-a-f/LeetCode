public class Solution
{
    public int ScoreDifference(int[] nums)
    {
        var (scoreDifference, player) = (0, +1);

        for (var i = 0; i < nums.Length; i++)
        {
            player *= nums[i] % 2 != 0 ? -1 : +1;
            player *= (i + 1) % 6 == 0 ? -1 : +1;
            scoreDifference += player * nums[i];
        }

        return scoreDifference;
    }
}