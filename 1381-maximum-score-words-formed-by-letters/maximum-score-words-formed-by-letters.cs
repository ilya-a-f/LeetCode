public class Solution
{
    public int MaxScoreWords(string[] words, char[] letters, int[] score)
    {
        var result = 0;
        var buffer = new StringBuilder();
        var count = Count(letters);

        for (var wordset = 0; wordset < 1 << words.Length; wordset++)
        {
            buffer.Clear();

            for (var i = 0; i < words.Length; i++)
                if ((wordset & (1 << i)) != 0)
                    buffer.Append(words[i]);
            
            var currentScore = CalcScore(buffer.ToString(), count, score);
            result = Math.Max(result, currentScore);
        }
        
        return result;
    }

    public int CalcScore(string str, int[] count, int[] score)
    {
        var currentScore = 0;
        var currentCount = count.ToArray();

        foreach (var c in str)
        {
            var f = currentCount[c - 'a'] -= 1;
            if (f < 0)
                return 0;

            currentScore += score[c - 'a'];
        }

        return currentScore;
    }

    public int[] Count(ReadOnlySpan<char> s)
    {
        var count = new int['z' - 'a' + 1];

        foreach (var c in s)
            count[c - 'a'] += 1;

        return count;
    }
}