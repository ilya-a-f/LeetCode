public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var curr = Array.ConvertAll(nums, num => num == key);
        var next = Array.ConvertAll(nums, num => false);

        while (k-- > 0)
        {
            for (var i = 0; i < nums.Length; i++)
            {
                next[i] =
                    curr.ElementAtOrDefault(i - 1) ||
                    curr.ElementAtOrDefault(i + 1) ||
                    curr.ElementAtOrDefault(i);
            }

            (curr, next) = (next, curr);
        }

        return [..Enumerable.Range(0, nums.Length).Where(i => curr[i])];
    }
}