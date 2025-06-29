public class Solution
{
    public IList<IList<int>> GroupThePeople(int[] groupSizes) =>
    [..
        from i in Enumerable.Range(0, groupSizes.Length)
        group i by groupSizes[i] into g
        from c in g.Chunk(g.Key)
        select c
    ];
}