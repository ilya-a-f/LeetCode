public class Solution
{
    public string[] SortPeople(string[] names, int[] heights)
    {
        var arr = Enumerable.Range(0, heights.Length).ToArray();
        Array.Sort(arr, (a, b) => heights[b] - heights[a]);
        return arr.Select(i => names[i]).ToArray();
    }
}