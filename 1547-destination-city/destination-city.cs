public class Solution
{
    public string DestCity(IList<IList<string>> paths) =>
        paths.Select(p => p[1]).Except(paths.Select(p => p[0])).Single();
}