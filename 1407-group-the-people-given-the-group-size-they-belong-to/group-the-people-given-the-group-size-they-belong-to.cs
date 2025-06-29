public class Solution
{
    public IList<IList<int>> GroupThePeople(int[] groupSizes) =>
    [..
        from gs in groupSizes.Index()
        group gs.Index by gs.Item into g
        from c in g.Chunk(g.Key)
        select c
    ];
}