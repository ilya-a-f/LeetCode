public class Solution
{
    static int allVowels = "aeiou".Aggregate(0, (a, c) => a | 1 << c);

    static bool IsVowel(char chr) => (1 << chr & allVowels) != 0;

    public int CountOfSubstrings(string word, int k)
    {
        var count = 0;

        for (var i = 0; i < word.Length; i++)
        {
            int vowels = 0, consonants = 0;

            for (var j = i; j < word.Length; j++)
            {
                if (IsVowel(word[j]))
                    vowels |= 1 << word[j];
                else
                    consonants += 1;

                if ((vowels & allVowels) == allVowels &&
                    consonants == k)
                    count += 1;
            }
        }

        return count;
    }
}