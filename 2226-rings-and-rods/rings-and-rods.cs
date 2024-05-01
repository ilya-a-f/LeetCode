public class Solution
{
    public int CountPoints(string rings) =>
    (
        from pair in rings.Chunk(2)
        let color = pair[0]
        let rod = pair[1]
        group color by rod into colors
        where colors.Distinct().Count() == 3
        select colors.Key
    ).Count();
}