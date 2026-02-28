public class Solution
{
    public int[] MinDistinctFreqPair(int[] nums)
    {
        Array.Sort(nums);
        var min = nums[0];
        var fmin = 0;
        var index = 0;

        while (index < nums.Length && nums[index] == min)
        {
            index += 1;
            fmin += 1;
        }

        while (index < nums.Length)
        {
            var fcandidate = 0;
            var candidate = nums[index];

            while (index < nums.Length && nums[index] == candidate)
            {
                fcandidate += 1;
                index += 1;
            }

            if (fcandidate != fmin)
                return [min, candidate];
        }

        return [-1, -1];
    }
}