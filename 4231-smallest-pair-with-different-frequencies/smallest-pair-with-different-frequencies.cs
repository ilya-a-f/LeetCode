public class Solution
{
    public int[] MinDistinctFreqPair(int[] nums)
    {
        Array.Sort(nums);
        int? fmin = null;
        var prevValue = nums[0];
        var prevFreq = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == prevValue)
            {
                prevFreq++;
            }
            else
            {
                if (fmin == null)
                    fmin = prevFreq;           // first group ends, lock in fmin
                else if (prevFreq != fmin)
                    return [nums[0], prevValue]; // valid pair found

                prevValue = nums[i];
                prevFreq = 1;
            }
        }

        // check the last group
        if (fmin != null && prevFreq != fmin)
            return [nums[0], prevValue];

        return [-1, -1];
    }
}