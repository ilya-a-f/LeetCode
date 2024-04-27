public class Solution
{
    public string[] FindRestaurant(string[] list1, string[] list2)
    {
        var dict1 = Enumerable.Range(0, list1.Length).ToDictionary(i => list1[i]);
        var result = new List<string>();
        var minIndexSum = int.MaxValue;

        for (var i = 0; i < list2.Length; i++)
        {
            if (dict1.TryGetValue(list2[i], out var index1))
            {
                var indexSum = index1 + i;
                if (indexSum < minIndexSum)
                {
                    minIndexSum = indexSum;
                    result.Clear();
                }

                if (indexSum == minIndexSum)
                {
                    result.Add(list2[i]);
                }
            }
        }

        return result.ToArray();                
    }
}