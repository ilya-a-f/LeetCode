public class Solution
{
    public int MaxCompatibilitySum(int[][] students, int[][] mentors)
    {
        var maxScore = 0;
        var scores = GetScores(students, mentors);
        var used = new bool[mentors.Length];
        Search(student: 0, sumScore: 0);
        return maxScore;

        void Search(int student, int sumScore)
        {
            if (student == students.Length)
            {
                maxScore = Math.Max(sumScore, maxScore);
                return;
            }

            for (var mentor = 0; mentor < mentors.Length; mentor++)
            {
                if (used[mentor])
                    continue;

                used[mentor] = true;
                var score = scores[student][mentor];
                Search(student + 1, sumScore + score);
                used[mentor] = false;
            }
        }
    }

    static int[][] GetScores(int[][] students, int[][] mentors)
    {
        var questions = students[0].Length;
        var scores = new int[students.Length][];

        for (var q = 0; q < questions; q++)
        for (var m = 0; m < mentors.Length; m++)
        for (var s = 0; s < students.Length; s++)
        {
            scores[s] ??= new int[mentors.Length];
            if (students[s][q] == mentors[m][q])
                scores[s][m] += 1;
        }

        return scores;;
    }
}