public class Solution
{
    public int GcdOfOddEvenSums(int n)
    {
        var sumOdd = Sum(1, n, 2);
        var sumEven = Sum(2, n, 2);
        return GCD(sumOdd, sumEven);
    }

    int Sum(int first, int count, int diff = -1) =>
	    (2 * first + diff * (count - 1)) * count / 2;

    int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);

}