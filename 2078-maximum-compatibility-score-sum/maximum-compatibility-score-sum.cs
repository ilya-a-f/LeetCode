public class Solution
{
    public int MaxCompatibilitySum(int[][] students, int[][] mentors)
    {
        var n = students[0].Length;
        var m = students.Length;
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
                var score = GetScore(index, i);
                Search(index + 1, curScore + score);
                used[i] = false;
            }
        }

        int GetScore(int student, int mentor)
        {
            var score = 0;

            for (var i = 0; i < n; i++)
            {
                var answerS = students[student][i];
                var answerM = mentors[mentor][i];
                score += answerS == answerM ? 1 : 0;
            }

            return score;
        }
    }
}