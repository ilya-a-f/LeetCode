public class Solution
{
    const int MaxN = 200_000_000;
    //static readonly BitArray IsPrime;
    static readonly List<int> PrimePalindromes;

    static Solution()
    {
        //IsPrime = BuildIsPrime(MaxN);
        PrimePalindromes = BuildPalindromes(MaxN);
    }

    public int PrimePalindrome(int n)
    {
        var index = PrimePalindromes.BinarySearch(n);
        var lowerBound = Math.Max(index, ~index);
        return PrimePalindromes[lowerBound];
    }

    static BitArray BuildIsPrime(int n)
    {
        var isPrime = new BitArray(n + 1, true);
        isPrime[0] = false;
        isPrime[1] = false;

        for (var i = 2; i * i <= n; i += 1)
        {
            if (isPrime[i])
            {
                for (var j = i * i; j <= n; j += i)
                    isPrime[j] = false;
            }
        }

        return isPrime;
    }

    static bool IsPrime(int n)
    {
        if (n == 2)
            return true;

        if (n == 1 || n % 2 == 0)
            return false;

        for (var i = 3; i * i <= n; i += 2)
        {
            if (n % i == 0)
                return false;        
        }

        return true;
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
}