public class Solution
{
    public int FinalValueAfterOperations(string[] operations) =>
        operations.Aggregate(0, (x, op) => op[1] == '+' ? ++x : --x);
}