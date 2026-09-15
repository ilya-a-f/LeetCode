public class Solution
{
    const int MaxN = 200_000_000;
    static List<int> primePalindromes = InitPrimePalindromes(MaxN);

    static List<int> InitPrimePalindromes(int n)
    {
        var prime = new BitArray(n + 1, true);
        prime[0] = false;
        prime[1] = false;

        for (var i = 2; i * i <= n; i += 1)
        {
            if (prime[i])
            {
                for (var j = i * i; j <= n; j += i)
                    prime[j] = false;
            }
        }

        var primePalindromes = new List<int>();

        for (var i = 0; i <= 9_999; i++)
        {
            int rank = 1, rev = 0;

            for (var tmp = i; tmp > 0; tmp /= 10)
            {
                rev = rev * 10 + tmp % 10;
                rank = rank * 10;
            }

            AddPrimePalindrome(i * rank + rev);

            for (var j = 0; j <= 9; j++)
                AddPrimePalindrome((i * 10 + j) * rank + rev);
        }

        primePalindromes.Sort();
        return primePalindromes;

        void AddPrimePalindrome(int palindrome)
        {
            if (palindrome <= n && prime[palindrome])
                primePalindromes.Add(palindrome);
        }
    }

    public int PrimePalindrome(int n)
    {
        var index = primePalindromes.BinarySearch(n);
        var lowerBound = Math.Max(index, ~index);
        return primePalindromes[lowerBound];
    }
}