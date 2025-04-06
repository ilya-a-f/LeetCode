public class Solution
{
    public IList<int> LargestDivisibleSubset(int[] nums)
    {
        var startIndex = 0;
        var next = new int[nums.Length];
        var lens = new int[nums.Length];

        Array.Fill(next, int.MinValue);
        Array.Fill(lens, 1);
        Array.Sort(nums);

        for (var i = nums.Length - 1; i >= 0; i--)
        for (var j = i + 1; j < nums.Length; j++)
        {
            if (nums[j] % nums[i] == 0 && lens[j] + 1 > lens[i])
            {
                lens[i] = lens[j] + 1;
                next[i] = j;

                if (lens[startIndex] < lens[i])
                    startIndex = i;
            }
        }

        var length = lens[startIndex];
        var result = new int[length];
        var index = startIndex;

        for (var i = 0; i < length; i++)
        {
            result[i] = nums[index];
            index = next[index];
        }

        return result;
    }
}