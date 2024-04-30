public class Solution
{
    public string DestCity(IList<IList<string>> paths)
    {
        var dict = paths.ToDictionary(path => path[0]);
        var city = paths[0][0];

        while (dict.TryGetValue(city, out var path))
            city = path[1];

        return city;
    }
}