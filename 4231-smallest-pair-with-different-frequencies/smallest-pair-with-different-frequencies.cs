public class Solution
{
    public int[] MinDistinctFreqPair(int[] nums)
    {
        Array.Sort(nums);
        var min = nums[0];
        var fmin = -1;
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
                if (prevValue == min)
                    fmin = prevFreq;          // lock in fmin on first group end
                else if (prevFreq != fmin)
                    return [min, prevValue];  // valid pair found

                prevValue = nums[i];
                prevFreq = 1;
            }
        }

        // check the last group
        if (prevValue != min && prevFreq != fmin)
            return [min, prevValue];

        return [-1, -1];
    }
}