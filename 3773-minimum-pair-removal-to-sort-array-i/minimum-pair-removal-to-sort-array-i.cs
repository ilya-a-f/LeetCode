public class Solution
{
    public int MinimumPairRemoval(int[] nums)
    {
        var result = 0;
        var list = new List<int>(nums);

        while (!IsNonDecreasing(list))
        {
            var idx = GetIndexOfMinPairSum(list);
            list[idx] += list[idx + 1];
            list.RemoveAt(idx + 1);
            result += 1;
        }

        return result;

        bool IsNonDecreasing(List<int> list)
        {
            for (var i = 1; i < list.Count; i++)
                if (list[i - 1] > list[i])
                    return false;
            
            return true;
        }

        int GetIndexOfMinPairSum(List<int> list)
        {
            var idx = int.MinValue;
            var sum = int.MaxValue;

            for (var i = 0; i < list.Count - 1; i++)
            {
                if (sum > list[i] + list[i + 1])
                {
                    sum = list[i] + list[i + 1];
                    idx = i;
                }
            }

            return idx;
        }
    }
}