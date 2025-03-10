public class Solution
{
    int allVowels = "aeiou".Aggregate(0, (a, c) => a | 1 << c);

    bool IsVowel(char c) => (1 << c & allVowels) != 0;

    public int CountOfSubstrings(string word, int k)
    {
        var count = 0;

        for (var i = 0; i < word.Length; i++)
        {
            var vowels = 0;
            var consonants = 0;

            for (var j = i; j < word.Length; j++)
            {
                if (IsVowel(word[j]))
                    vowels |= 1 << word[j];
                else
                    consonants += 1;

                if (consonants == k && (vowels & allVowels) == allVowels)
                    count += 1;
            }
        }

        return count;
    }
}