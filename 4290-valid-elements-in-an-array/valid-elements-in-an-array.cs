public class Solution
{
    public IList<int> FindValidElements(int[] nums)
    {
        var max = int.MinValue;
        var counter = 0;
        var lastIndex = 0;

        foreach (var idx in Forward())
        {
            max = Math.Max(nums[idx], max);
            lastIndex = idx;
            counter += 1;
        }

        foreach (var idx in Backward())
        {
            if (idx == lastIndex)
                break;

            counter += 1;

            if (nums[idx] == max)
                break;
        }

        var result = new int[counter];

        var index = 0;
        foreach (var idx in Forward())
            result[index++] = nums[idx];

        index = 1;
        foreach (var idx in Backward())
            result[^index++] = nums[idx];

        return result;

        IEnumerable<int> Forward()
        {
            var max = nums[0];
            yield return 0;

            for (var i = 0; i < nums.Length; i++)
            {
                if (max < nums[i])
                {
                    max = nums[i];
                    yield return i;
                }
            }
        }

        IEnumerable<int> Backward()
        {
            var max = nums[^1];
            yield return nums.Length - 1;

            for (var i = nums.Length - 1; i >= 0; i--)
            {
                if (max < nums[i])
                {
                    max = nums[i];
                    yield return i;
                }
            }
        }
    }
}