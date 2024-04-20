public class Solution
{
    public IList<IList<int>> MergeSimilarItems(int[][] items1, int[][] items2) =>
    (
        from item in items1.Concat(items2)
        group item by item[0] into gr
        orderby gr.Key
        select new int[] { gr.Key, gr.Sum(gr => gr[1]) }
    ).ToList<IList<int>>();
}