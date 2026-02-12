public class Solution
{
    public int DominantIndices(int[] nums, int sum = 0) =>
        nums.Reverse().Index().Count(p => p.Item * ++p.Index > (sum += p.Item));

/*
        for (var i = 1; i <= nums.Length; i++)
        {
            sum += nums[^i];

            if (nums[^i] * i > sum)
                result += 1;
        }

        return result;
    }
    */
}