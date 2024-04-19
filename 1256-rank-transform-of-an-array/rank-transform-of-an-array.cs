public class Solution
{
    public int[] ArrayRankTransform(int[] arr)
    {
        var dict = new SortedDictionary<int, List<int>>();

        for (var i = 0; i < arr.Length; i++)
        {
            dict.TryAdd(arr[i], new List<int>());
            dict[arr[i]].Add(i);
        }

        var result = new int[arr.Length];
        var rank = 0;

        foreach (var (num, indexes) in dict)
        {
            rank += 1;
            foreach (var i in indexes)
                result[i] = rank;
        }

        return result;
    }
}