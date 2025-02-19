public class Solution
{
    public int[][] HighFive(int[][] items)
    {
        var dict = new Dictionary<int, List<int>>();
        const int topScoreCount = 5;

        foreach (var item in items)
        {
            var id = item[0];
            var score = item[1];

            if (!dict.TryGetValue(id, out var scores))
                dict[id] = scores = new(topScoreCount + 1);

                TryInsert(scores, score);
        }

        var result = new List<int[]>();

        foreach (var (id, scores) in dict)
        {
            var sum = scores.Sum();
            var average = sum / scores.Count;
            result.Add([id, average]);
        }

        result.Sort((a, b) => a[0] - b[0]);
        return result.ToArray();

        void TryInsert(List<int> scores, int score)
        {
            var inserted = false;
            
            for (var i = 0; !inserted && i < scores.Count; i++)
            {
                if (scores[i] < score)
                {
                    scores.Insert(i, score);
                    inserted = true;
                    break;
                }
            }

            if (!inserted)
                scores.Add(score);

            if (scores.Count > 5)
                scores.RemoveAt(scores.Count - 1);
        }
    }
}