public class Solution
{
    public int MinimumPairRemoval(int[] nums)
    {
        var result = 0;
        var list = nums.ToList();

        while (!IsNonDecreasing(list))
        {
            var i = FindMinSumIndex(list);
            list[i + 1] += list[i];
            list.RemoveAt(i);
            result += 1;
        }

        return result;
    }

    public bool IsNonDecreasing(List<int> list)
    {
        for (var i = 1; i < list.Count; i++)
            if (list[i] < list[i - 1])
                return false;

        return true;
    }

    public int FindMinSumIndex(List<int> list)
    {
        var idx = int.MinValue;
        var min = int.MaxValue;

        for (var i = 0; i < list.Count - 1; i++)
        {
            var sum = list[i] + list[i + 1];
            if (sum < min)
            {
                min = sum;
                idx = i;
            }
        }

        return idx;
    }
}