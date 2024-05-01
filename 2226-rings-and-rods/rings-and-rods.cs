public class Solution
{
    public int CountPoints(string rings) =>
    (
        from pair in rings.Chunk(2)
        let color = pair[0]
        let rod = pair[1]
        group (rod, color) by rod into gr
        where gr.Select(p => p.color).Distinct().Count() == 3
        select gr.Key
    ).Count();
}