public class Solution
{
    public string FindSmallestRegion(IList<IList<string>> regions, string region1, string region2)
    {
        var parents = new Dictionary<string, string>();

        foreach (var region in regions)
        foreach (var child in region.Skip(1))
            parents[child] = region.First();

        var p1 = region1;
        var p2 = region2;

        while (p1 != p2)
        {
            p1 = parents.GetValueOrDefault(p1, region2);
            p2 = parents.GetValueOrDefault(p2, region1);
        }

        return p1;
    }
}