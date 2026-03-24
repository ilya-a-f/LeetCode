public class Solution
{
    public int LadderLength(string beginWord, string endWord, IList<string> wordList)
    {
        var visited = new HashSet<string>();
        var queue = new Queue<string>();
        queue.Enqueue(beginWord);
        visited.Add(beginWord);

        for (var mutation = 1; queue.Count > 0; mutation++)
        for (var count = queue.Count; count > 0; count--)
        {
            var gene = queue.Dequeue();

            foreach (var candidate in wordList)
            {
                if (Difference(gene, candidate) != 1)
                    continue;

                if (candidate == endWord)
                    return mutation + 1;

                if (visited.Add(candidate))
                    queue.Enqueue(candidate);
            }
        }

        return 0;

        int Difference(string s, string t)
        {
            var diff = 0;

            for (var i = 0; i < s.Length; i++)
                diff += s[i] != t[i] ? 1 : 0;

            return diff;
        }

        
    }
}