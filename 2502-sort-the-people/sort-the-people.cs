public class Solution
{
    public string[] SortPeople(string[] names, int[] heights) =>
        [..names.Zip(heights).OrderByDescending(p => p.Second).Select(p => p.First)];
}