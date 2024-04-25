public class Solution
{
    public int FinalValueAfterOperations(string[] operations) =>
        operations.Aggregate(
            seed: 0,
            func: (x, op) => op switch
            {
                "++X" or "X++" => x += 1,
                "--X" or "X--" => x -= 1,
            });
}