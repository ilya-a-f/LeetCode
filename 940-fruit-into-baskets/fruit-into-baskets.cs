public class Solution
{
    public int TotalFruit(int[] fruits)
    {
        var left = 0;
        var freq = new Dictionary<int, int>();
        var result = 0;
        
        for (var right = 0; right < fruits.Length; right++)
        {
            var fruit =fruits[right];
            freq.TryAdd(fruit, 0);
            freq[fruit] += 1;

            while (freq.Count > 2)
            {
                if (--freq[fruits[left]] == 0)
                    freq.Remove(fruits[left]);
                left += 1;
            }

            result = Math.Max(result, right - left + 1);
        }

        return result;
    }
}