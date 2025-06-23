public class Solution
{
    public long KMirror(int k, int n)
    {
        var result = 0L;
        var enum1 = Palindrome(k).GetEnumerator();
        var enum2 = Palindrome(10).GetEnumerator();

        while (n >= 0)
        {
            if (enum1.Current < enum2.Current)
            {
                enum1.MoveNext();
                continue;
            }

            if (enum1.Current > enum2.Current)
            {
                enum2.MoveNext();
                continue;
            }

            result += enum1.Current;
            enum1.MoveNext();
            enum2.MoveNext();
            n -= 1;
        }

        return result;
    }

    bool IsPalindrome10(long num)
    {
        var str = num.ToString();

        for (var i = 0; i < str.Length / 2; i++)
            if (str[i] != str[^(i + 1)])
                return false;

        return true;
    }

    public IEnumerable<long> Palindrome(int k)
    {
        for (var i = 1L; i < k; i++)
            yield return i;

        for (var rang = 1L;; rang++)
        {
            foreach (var half in HalfPalindrome(k, rang))
            {
                var result = 0L;

                for (var i = rang - 1; i >= 0; i--)
                    result = result * k + half[i];

                for (var i = 0; i < rang; i++)
                    result = result * k + half[i];

                yield return result;
            }

            foreach (var half in HalfPalindrome(k, rang))
            {
                var result = 0L;

                for (var i = rang - 1; i >= 0; i--)
                    result = result * k + half[i];

                result *= k;

                for (var i = 0; i < rang; i++)
                    result = result * k + half[i];
                
                for (var i = 0; i < k; i++)
                    yield return result + i * (int)Math.Pow(k, rang);
            }
        }
    }

    public IEnumerable<int[]> HalfPalindrome(long k, long len)
    {
        var i = 0;
        var buf = new int[len];

        if (len == 0)
            yield break;

        buf[^1] = 1;
        yield return buf;

        while (true)
        {
            if (i < len && buf[i] != k - 1)
            {
                buf[i] += 1;
            }
            else
            {
                while (i < len && buf[i] == k - 1)
                    buf[i++] = 0;

                if (i < len)
                    buf[i] += 1;
                else
                    break;

                i = 0;
            }

            yield return buf;
        }
    }
}