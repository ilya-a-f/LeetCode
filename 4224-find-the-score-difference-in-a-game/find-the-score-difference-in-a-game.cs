public class Solution
{
    public int ScoreDifference(int[] nums)
    {
        var score = 0;
        var swap = +1;

        for (var i = 0; i < nums.Length; i++)
        {
            swap *= nums[i] % 2 != 0 ? -1 : +1;
            swap *= (i + 1) % 6 == 0 ? -1 : +1;
            score += swap * nums[i];
        }

        return score;
    }
}