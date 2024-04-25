public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var result = new HashSet<int>();

        var left = -(nums.Length + 1000);
        var right = nums.Length + 1000;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] == key)
                left = i;

            if (i - left <= k)
                result.Add(i);

            var j = nums.Length - i - 1;

            if (nums[j] == key)
                right = j;
            
            if (right - j <= k)
                result.Add(j);
        }

        return result.Order().ToList();
    }
}