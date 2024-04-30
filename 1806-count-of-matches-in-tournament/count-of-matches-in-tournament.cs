public class Solution
{
    public int NumberOfMatches(int n)
    {
        var result = 0;

        while (n != 1)
        {
            result += int.IsEvenInteger(n) ? n / 2 : (n - 1) / 2;
            n = int.IsEvenInteger(n) ? n / 2 : (n - 1) / 2 + 1;
        }

        return result;
    }
}