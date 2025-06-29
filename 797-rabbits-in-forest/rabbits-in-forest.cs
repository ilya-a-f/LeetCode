public class Solution
{
    public int NumRabbits(int[] answers) =>
        answers.GroupBy(a => a + 1).Sum(g => (g.Count() + g.Key - 1) / g.Key * g.Key);
}