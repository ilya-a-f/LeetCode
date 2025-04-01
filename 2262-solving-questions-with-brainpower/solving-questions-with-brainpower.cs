public class Solution
{
    public long MostPoints(int[][] questions)
    {
        var max = new long[questions.Length];

        for (var i = questions.Length - 1; i >= 0; i--)
        {
            var points = questions[i][0];
            var brainpower = questions[i][1];
            var skip = max.ElementAtOrDefault(i + 1);
            var solve = max.ElementAtOrDefault(i + 1 + brainpower) + points;
            max[i] = Math.Max(skip, solve);
        }

        return max[0];
    }
}