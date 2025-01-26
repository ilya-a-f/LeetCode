public class Solution
{
    public string KthDistinct(string[] arr, int k) =>
    (
        from str in arr
        group str by str into gr
        where gr.Count() == 1
        select gr.Key
    ).ElementAtOrDefault(k - 1) ?? string.Empty;
}