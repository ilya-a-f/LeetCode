public class Solution
{
    public int WordCount(string[] startWords, string[] targetWords)
    {
        var masks = startWords.Select(Mask).ToHashSet();
        var result = 0;

        foreach (var word in targetWords)
        {
            var mask = Mask(word);

            if (word.Any(c => masks.Contains(mask ^ 1 << c)))
                result += 1;
        }

        return result;

        int Mask(string s)
        {
            var mask = 0;

            foreach (var c in s)
                mask |= 1 << c;

            return mask;
        }
    }
}