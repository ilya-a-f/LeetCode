public class Solution
{
    public string[] FindRestaurant(string[] list1, string[] list2)
    {
        var dict1 = Enumerable.Range(0, list1.Length)
            .ToDictionary(i => list1[i]);

        var dict2 = Enumerable.Range(0, list2.Length)
            .ToDictionary(i => list2[i]);

        var min = int.MaxValue;
        var result = new List<string>();

        foreach (var (str1, i) in dict1)
        {
            if (dict2.TryGetValue(str1, out var j))
            {
                if (i + j < min) result.Clear();
                min = Math.Min(i + j, min);
                if (i + j == min) result.Add(str1);
            }
        }

        return result.ToArray();
    }
}