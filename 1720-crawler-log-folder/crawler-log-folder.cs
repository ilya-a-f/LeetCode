public class Solution
{
    public int MinOperations(string[] logs) =>
        logs.Aggregate(0, (a, log) => log switch
        {
            "../" => Math.Max(a - 1, 0),
            "./" => a,
            _ => a + 1,
        });
}