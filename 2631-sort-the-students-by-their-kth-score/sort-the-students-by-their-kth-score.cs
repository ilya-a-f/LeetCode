public class Solution
{
    public int[][] SortTheStudents(int[][] score, int k) =>
        score.OrderByDescending(s => s.ElementAt(k)).ToArray();
}