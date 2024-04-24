public class Solution
{
    public int CountSymmetricIntegers(int low, int high) =>
        Enumerable.Range(low, high - low + 1)
            .Count(x => IsSymmetric(x, (int)Math.Log10(x) + 1));

    public bool IsSymmetric(int x, int n) =>
        int.IsEvenInteger(n) && 0 ==
            Enumerable.Range(0, n).Sum(i =>
            {
                (x, var d) = int.DivRem(x, 10);
                return (i < n / 2) ? d : -d;
            });
}