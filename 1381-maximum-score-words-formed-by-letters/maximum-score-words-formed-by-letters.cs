public class Solution
{
    public int MaxScoreWords(string[] words, char[] letters, int[] score)
    {
        var count = Count(letters); 
        return GetSubsets(words).Max(s => CalcScore(s, count, score));
    }

    public IEnumerable<string> GetSubsets(string[] words)
    {
        var total = 1 << words.Length;
        var buffer = new StringBuilder();

        for (var subset = 0; subset < total; subset++)
        {
            buffer.Clear();

            for (var i = 0; i < words.Length; i++)
                if ((subset & (1 << i)) != 0)
                    buffer.Append(words[i]);

            yield return buffer.ToString();
        }
    }

    public int CalcScore(string s, int[] count, int[] score)
    {
        var curScore = 0;
        var curCount = count.ToArray();

        foreach (var c in s)
        {
            var f = curCount[c - 'a'] -= 1;
            if (f < 0)
                return 0;

            curScore += score[c - 'a'];
        }

        return curScore;
    }

    public int[] Count(char[] s)
    {
        var count = new int['z' - 'a' + 1];

        foreach (var c in s)
            count[c - 'a'] += 1;

        return count;
    }
}