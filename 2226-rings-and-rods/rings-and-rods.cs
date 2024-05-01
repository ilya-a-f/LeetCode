public class Solution
{
    public int CountPoints(string rings) => rings
        .Chunk(2)
        .GroupBy(c => c[1])
        .Count(gr => gr.Select(c => c[0]).Distinct().Count() == 3);
}