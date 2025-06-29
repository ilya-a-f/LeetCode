public class Solution
{
    public int NumRabbits(int[] answers) 
    {
        return answers
        .GroupBy(a => a)
        .Sum(g => g.Chunk(g.Key + 1).Count() * (g.Key + 1));
    }
}