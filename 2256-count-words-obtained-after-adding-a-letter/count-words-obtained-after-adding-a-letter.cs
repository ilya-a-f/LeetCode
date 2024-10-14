public class Solution
{
    public int WordCount(string[] startWords, string[] targetWords)
    {
        var masks = startWords.Select(Mask).ToHashSet();
        var result = 0;

        return targetWords.Count(word =>
        {
            var mask = Mask(word);
            return word.Any(c => masks.Contains(mask ^ 1 << c));
        });

        int Mask(string s)
        {
            var mask = 0;

            foreach (var c in s)
                mask |= 1 << c;

            return mask;
        }
    }
}