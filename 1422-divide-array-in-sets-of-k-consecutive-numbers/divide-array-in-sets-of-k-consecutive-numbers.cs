public class Solution
{
    public bool IsPossibleDivide(int[] nums, int k)
    {
        var dict = nums.GroupBy(h => h)
            .ToDictionary(g => g.Key, g => g.Count());

        while (dict.Count > 0)
        {
            var num = dict.Keys.First();

            while (dict.ContainsKey(num - 1))
                num = num - 1;

            for (var i = 0; i < k; i++)
            {
                if (!dict.ContainsKey(num + i))
                    return false;

                if (--dict[num + i] == 0)
                    dict.Remove(num + i);
            }
        }

        return true;
    }
}