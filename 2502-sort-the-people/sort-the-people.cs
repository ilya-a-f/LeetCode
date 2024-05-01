public class Solution
{
    public string[] SortPeople(string[] names, int[] heights) => names
        .Zip(heights, (name, height) => (name, height))
        .OrderByDescending(p => p.height)
        .Select(p => p.name)
        .ToArray();
}