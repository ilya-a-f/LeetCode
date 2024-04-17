public class Solution
{
    public string KthDistinct(string[] arr, int k) =>
    (
        from a in arr
        group a by a into g
        where g.Count() == 1
        select g.Key
    ).ElementAtOrDefault(k - 1) ?? string.Empty;
}