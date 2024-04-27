public class Solution
{
    public string[] FindRestaurant(string[] list1, string[] list2)
    {
        var dict1 = Enumerable.Range(0, list1.Length)
            .ToDictionary(i => list1[i]);

        var minIndexSum = int.MaxValue;
        var result = new List<string>();

        for (var index2 = 0; index2 < list2.Length; index2++)
        {
            if (dict1.TryGetValue(list2[index2], out var index1))
            {
                var indexSum = index1 + index2;

                if (indexSum < minIndexSum)
                {
                    result.Clear();
                    minIndexSum = indexSum;
                }

                if (indexSum == minIndexSum)
                {
                    result.Add(list2[index2]);
                }
            }
        }

        return result.ToArray();
    }
}