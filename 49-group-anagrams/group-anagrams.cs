public class Solution
{
    public IList<IList<string>> GroupAnagrams(string[] strs) => strs
        .GroupBy(str => string.Concat(str.Order()))
        .Select(gr => gr.ToList())
        .ToList<IList<string>>();
}
