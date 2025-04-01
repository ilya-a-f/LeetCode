public class Solution
{
    public long MostPoints(int[][] questions)
    {
        var max = new long[questions.Length];

        for (var i = questions.Length - 1; i >= 0; i--)
        {
            var points = questions[i][0];
            var brainpower = questions[i][1];
            var skip = i + 1 < max.Length ? max[i + 1] : 0;
            var solve = (i + 1 + brainpower < max.Length ? max[i + 1 + brainpower] : 0) + points;
            max[i] = Math.Max(skip, solve);
        }

        return max[0];
    }
}