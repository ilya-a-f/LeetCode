public class Solution
{
    public int FinalValueAfterOperations(string[] operations) =>
        operations.Aggregate(0, (x, op) => op switch
        {
            "++X" or "X++" => x += 1,
            "--X" or "X--" => x -= 1,
        });
}