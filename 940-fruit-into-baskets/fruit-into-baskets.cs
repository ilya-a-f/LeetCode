public class Solution
{
    public int TotalFruit(int[] fruits)
    {
        var left = 0;
        var result = 0;
        var dict = new Dictionary<int, int>();

        for (var right = 0; right < fruits.Length; right++)
        {
            dict.TryAdd(fruits[right], 0);
            dict[fruits[right]] += 1;

            while (dict.Count > 2)
            {
                dict[fruits[left]] -= 1;

                if (dict[fruits[left]] == 0)
                    dict.Remove(fruits[left]);

                left += 1;
            }

            result = Math.Max(result, right - left + 1);
        }

        return result;
    }
}