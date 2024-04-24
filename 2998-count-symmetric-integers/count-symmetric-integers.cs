public class Solution
{
    public int CountSymmetricIntegers(int low, int high) =>
        Enumerable.Range(low, high - low + 1).Count(IsSymmetric);

    public bool IsSymmetric(int x)
    {
        var sum = 0;
        var n = (int)Math.Log10(x) + 1;

        if (int.IsOddInteger(n))
            return false;
        
        n /= 2;

        while (x > 0)
        {
            var d = x % 10;
            sum += (n-- > 0) ? d : -d;
            x /= 10;
        }

        return sum == 0;
    }
}