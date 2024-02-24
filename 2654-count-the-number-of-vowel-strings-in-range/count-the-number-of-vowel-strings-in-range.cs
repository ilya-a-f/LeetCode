public class Solution
{
    HashSet<char> vowels = new() { 'a', 'e', 'i', 'o', 'u' };

    public int VowelStrings(string[] words, int left, int right) =>
        words[left..(right + 1)].Count(w =>
            vowels.Contains(w[0]) &&
            vowels.Contains(w[^1]));
}