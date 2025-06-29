public class Solution
{
    public IList<IList<int>> GroupThePeople(int[] groupSizes) =>
    [..
        from s in groupSizes.Index()
        group s.Index by s.Item into g
        from c in g.Chunk(g.Key)
        select c
    ];
}