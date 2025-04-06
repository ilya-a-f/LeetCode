public class Solution
{
    public IList<int> LargestDivisibleSubset(int[] nums)
    {
        var start = 0;
        var next = new int[nums.Length];
        var lens = new int[nums.Length];

        Array.Sort(nums);
        Array.Fill(lens, 1);
        Array.Fill(next, int.MinValue);

        for (var i = nums.Length - 1; i >= 0; i--)
        for (var j = nums.Length - 1; j >  i; j--)
        {
            if (nums[j] % nums[i] == 0 && lens[i] < lens[j] + 1)
            {
                lens[i] = lens[j] + 1;
                next[i] = j;

                if (lens[start] < lens[i])
                    start = i;
            }
        }

        var result = new List<int>(lens[start]);
        for (var i = start; i != int.MinValue; i = next[i])
            result.Add(nums[i]);

        return result;
    }
}