public class Solution
{
    public string[] FindRestaurant(string[] list1, string[] list2)
    {
        var min = int.MaxValue;
        var result = new List<string>();
        var dict1 = Enumerable.Range(0, list1.Length).ToDictionary(i => list1[i]);
        var dict2 = Enumerable.Range(0, list2.Length).ToDictionary(i => list2[i]);

        foreach (var commonStr in dict1.Keys.Where(dict2.ContainsKey))
        {
            var i = dict1[commonStr];
            var j = dict2[commonStr];

            if (i + j < min)
            {
                result.Clear();
                min = i + j;
            }

            if (i + j == min)
            {
                result.Add(commonStr);
            }
        }

        return result.ToArray();
    }
}