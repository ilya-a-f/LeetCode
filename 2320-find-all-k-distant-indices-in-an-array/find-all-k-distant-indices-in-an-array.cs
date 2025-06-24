public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var result = new List<int>();

        for (int i = 0, j = 0; i < nums.Length; i++)
        {
            if (nums[i] != key)
                continue;

            j = Math.Max(j, i - k);

            while (j < i + k + 1 && j < nums.Length)
                result.Add(j++);
        }

        return result;
    }
}