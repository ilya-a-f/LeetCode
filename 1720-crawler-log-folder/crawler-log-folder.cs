public class Solution
{
    public int MinOperations(string[] logs) =>
        logs.Aggregate(0, (dir, log) => log switch
        {
            "../" when dir != 0 => dir - 1,
            "../" when dir == 0 => 0,
            "./" => dir,
            _ => dir + 1,
        });
}