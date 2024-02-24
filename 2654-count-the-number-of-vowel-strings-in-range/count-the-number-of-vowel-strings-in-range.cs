public class Solution
{
    public int VowelStrings(string[] words, int left, int right) =>
        words[left..(right + 1)]
            .Count(w => "aeiou".Contains(w[0]) && "aeiou".Contains(w[^1]));
}