public class Solution
{
    const int MaxN = 1_000_000_000;
    static HashSet<int> ValidSums = new(50);

    static Solution()
    {
        var (f1, f2) = (0, 2);

        while (f1 + f2 <= MaxN)
        {
            ValidSums.Add(f1 + f2);
            (f1, f2) = (f2, f1 + f2);
        }

        Console.WriteLine(ValidSums.Count);
    }

    public bool ThreeFibonacciSum(int n) =>
        int.IsEvenInteger(n) && ValidSums.Contains(n);
}