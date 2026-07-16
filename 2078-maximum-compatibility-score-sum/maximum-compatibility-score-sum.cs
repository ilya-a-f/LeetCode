public class Solution
{
    public int MaxCompatibilitySum(int[][] students, int[][] mentors)
    {
        var n = students[0].Length;
        var m = students.Length;
        var scores = GetScores();
        var result = 0;
        var used = new bool[m];
        Search(index: 0, 0);
        return result;

        void Search(int index, int curScore)
        {
            if (index == m)
            {
                result = Math.Max(result, curScore);
                return;
            }

            for (var i = 0; i < m; i++)
            {
                if (used[i])
                    continue;
                
                used[i] = true;
                var score = scores[index][i];
                Search(index + 1, curScore + score);
                used[i] = false;
            }
        }

        int[][] GetScores()
        {
            var scores = new int[m][];

            for (var i = 0; i < m; i++)
            for (var j = 0; j < m; j++)
            for (var k = 0; k < n; k++)
            {
                scores[i] ??= new int[m];
                var answerS = students[i][k];
                var answerM = mentors[j][k];
                scores[i][j] += answerS == answerM ? 1 : 0;
            }

            return scores;
        }
    }
}