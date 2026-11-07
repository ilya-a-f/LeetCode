public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        int n = s.Length;
        const int alpha = 26;

        // prefix[c, i] = count of character ('a'+c) in s[0..i-1]
        var prefix = new int[alpha, n + 1];
        for (int i = 0; i < n; i++)
        {
            for (int c = 0; c < alpha; c++)
                prefix[c, i + 1] = prefix[c, i];
            prefix[s[i] - 'a', i + 1]++;
        }

        // O(1) query: count of character c within s[l..r)
        int CountInRange(int c, int l, int r) => prefix[c, r] - prefix[c, l];

        var fst = new int[alpha];
        var lst = new int[alpha];
        Array.Fill(fst, -1);
        Array.Fill(lst, -1);

        for (int i = 0; i < n; i++)
        {
            int c = s[i] - 'a';
            if (fst[c] == -1) fst[c] = i;
            lst[c] = i;
        }

        int result = 0;
        for (int outer = 0; outer < alpha; outer++)
        {
            if (fst[outer] == -1 || lst[outer] - fst[outer] < 2) continue;

            for (int inner = 0; inner < alpha; inner++)
                if (CountInRange(inner, fst[outer] + 1, lst[outer]) > 0)
                    result++;
        }

        return result;
    }
}