public class Solution
{
    public IList<string> GetWordsInLongestSubsequence(string[] words, int[] groups)
    {
        var n = words.Length;
        var maxlens = new int[n];
        var previdx = new int[n];
        Array.Fill(maxlens, 1);
        Array.Fill(previdx, -1);

        for (var i = 0; i < n; i++)
        for (var j = 0; j < i; j++)
        {
            if (groups[i] != groups[j] &&
                words[i].Length == words[j].Length &&
                HammingDistance(words[i], words[j]) == 1 &&
                maxlens[j] + 1 > maxlens[i])
            {
                maxlens[i] = maxlens[j] + 1;
                previdx[i] = j;
            }
        }

        //Console.WriteLine(string.Join(",", maxlens));
        //Console.WriteLine(string.Join(",", previdx));
        var startIdx = Enumerable.Range(0, n).MaxBy(i => maxlens[i]);
        //Console.WriteLine(startIdx);

        var result = new List<string>();
        for (var idx = startIdx; idx != -1; idx = previdx[idx])
        {
            result.Add(words[idx]);
        }

        result.Reverse();
        return result;

        int HammingDistance(string word1, string word2)
        {
            if (word1.Length != word2.Length)
                return int.MaxValue;

            var dist = 0;

            for (var i = 0; i < word1.Length; i++)
                dist += word1[i] != word2[i] ? 1 : 0;

            return dist;
        }
    }
}