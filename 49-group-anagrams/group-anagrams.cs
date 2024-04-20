public class Solution
{
    public IList<IList<string>> GroupAnagrams(string[] strs) =>
    (
        from str in strs
        group str by string.Concat(str.OrderBy(c => c)) into gr
        select gr.ToList()
    ).ToList<IList<string>>();
}
