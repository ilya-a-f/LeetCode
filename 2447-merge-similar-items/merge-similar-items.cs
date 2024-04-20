public class Solution
{
    public IList<IList<int>> MergeSimilarItems(int[][] items1, int[][] items2) =>
        items1.Concat(items2)
            .GroupBy(item => item[0], item => item[1])
            .Select(gr => new int[] { gr.Key, gr.Sum() })
            .OrderBy(item => item[0])
            .ToList<IList<int>>();
}