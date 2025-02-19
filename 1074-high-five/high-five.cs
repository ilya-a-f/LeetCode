public class Solution
{
    public int[][] HighFive(int[][] items)
    {
        var dict = new SortedDictionary<int, PriorityQueue<int, int>>();
        const int topScoreCount = 5;

        foreach (var item in items)
        {
            var id = item[0];
            var score = item[1];

            if (!dict.TryGetValue(id, out var scores))
                dict[id] = scores = new(topScoreCount + 1);

            scores.Enqueue(score, score);
            if (scores.Count > topScoreCount)
                scores.Dequeue();
        }

        var result = new List<int[]>();

        foreach (var (id, scores) in dict)
        {
            var total = scores.UnorderedItems.Sum(it => it.Element);
            var average = total / scores.Count;
            result.Add([id, average]);
        }

        return result.ToArray();
    }
}