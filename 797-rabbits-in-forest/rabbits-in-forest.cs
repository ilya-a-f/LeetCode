public class Solution
{
    public int NumRabbits(int[] answers) =>
        answers.GroupBy(a => a + 1, (k, g) => (g.Count() + k - 1) / k * k).Sum();
}