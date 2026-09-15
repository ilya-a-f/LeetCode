public class Solution
{
    const int MaxN = 200_000_000;
    static List<int> PrimePalindromes = BuildPalindromes(MaxN);

    public int PrimePalindrome(int n)
    {
        var index = PrimePalindromes.BinarySearch(n);
        var lowerBound = Math.Max(index, ~index);
        return PrimePalindromes[lowerBound];
    }

    static List<int> BuildPalindromes(int n)
    {
        var primePalindromes = new List<int>();

        for (var i = 0; i <= 9_999; i++)
        {
            int rank = 1, rev = 0;

            for (var tmp = i; tmp > 0; tmp /= 10)
            {
                rev = rev * 10 + tmp % 10;
                rank = rank * 10;
            }

            var palindrome = i * rank + rev;
            if (palindrome <= n && IsPrime(palindrome))
                primePalindromes.Add(palindrome);

            for (var j = 0; j <= 9; j++)
            {
                palindrome = (i * 10 + j) * rank + rev;
                if (palindrome <= n && IsPrime(palindrome))
                    primePalindromes.Add(palindrome);
            }
        }

        primePalindromes.Sort();
        return primePalindromes;
    }

    static bool IsPrime(int n)
    {
        if (n <= 2 || n % 2 == 0) 
            return n == 2;

        for (var i = 3; i * i <= n; i += 2)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }
}