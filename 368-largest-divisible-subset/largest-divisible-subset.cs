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

        var result = new int[lens[startIndex]];

        for (int i = 0, index = startIndex; index != int.MinValue; i++, index = next[index])
        {
            result[i] = nums[index];
        }

        return result;
    }
}