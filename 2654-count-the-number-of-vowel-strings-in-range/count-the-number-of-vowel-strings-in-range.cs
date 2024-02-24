public class Solution
{
    HashSet<char> vowels = new() { 'a', 'e', 'i', 'o', 'u' };

    public int VowelStrings(string[] words, int left, int right) =>
        words[left..(right + 1)]
            .Count(word =>
                vowels.Contains(word[0]) &&
                vowels.Contains(word[^1]));
}