public class Solution
{
    public int DominantIndices(int[] nums, int sum = 0) =>
        nums.Reverse().Select((num, i) => num * (i + 1) > (sum += num)).Count(f => f);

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