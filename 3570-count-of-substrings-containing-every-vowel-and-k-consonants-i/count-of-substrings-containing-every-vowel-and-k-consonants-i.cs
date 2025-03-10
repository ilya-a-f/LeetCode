public class Solution
{
    static int vowels = "aeiou".Aggregate(0, (a, c) => a | 1 << c);

    public int CountOfSubstrings(string word, int k)
    {
        var result = 0;
        var v = 0; // set of vowels
        var c = 0; // counter of consonants

        for (var i = 0; i < word.Length; i++, v = 0, c = 0)
        for (var j = i; j < word.Length; j++)
        {
            if ((vowels & 1 << word[j]) != 0)
                v |= 1 << word[j];
            else
                c += 1;

            if ((vowels ^ v) == 0 && c == k)
                result += 1;
            
            if (c > k)
                break;
        }

        return result;
    }
}