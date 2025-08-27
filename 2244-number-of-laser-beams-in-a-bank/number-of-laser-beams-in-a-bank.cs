public class Solution
{
    public int NumberOfBeams(string[] bank, int prev = 0) =>
        bank.Select(row => row.Sum(cell => cell - '0'))
            .Where(devices => devices != 0)
            .Sum(devices => prev * (prev = devices));
}