public class Solution
{
    public int MinOperations(string[] logs) =>
        logs.Aggregate(0, (dir, log) => log switch
        {
            "../" => Math.Max(dir - 1, 0),
            "./" => dir,
            _ => dir + 1,
        });
}