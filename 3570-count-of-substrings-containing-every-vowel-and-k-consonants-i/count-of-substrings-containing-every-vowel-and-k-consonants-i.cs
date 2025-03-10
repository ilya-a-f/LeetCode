public class Solution
{
    static int allVowels = "aeiou".Aggregate(0, (a, c) => a | 1 << c);

    public int CountOfSubstrings(string word, int k)
    {
        var result = 0;

        for (var i = 0; i < word.Length; i++)
        {
            var consonants = 0;
            var vowels = 0;

            for (var j = i; j < word.Length; j++)
            {
                if ((1 << word[j] & allVowels) != 0)
                    vowels |= 1 << word[j];
                else
                    consonants += 1;
                
                if (consonants == k && (vowels & allVowels) == allVowels)
                    result += 1;
                
                if (consonants > k)
                    break;
            }
        }

        return result;
    }
}