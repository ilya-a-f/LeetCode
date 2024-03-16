public class Solution
{
    public bool HasAlternatingBits(int n) =>
        Convert.ToString(n, 2)
            .Skip(1)
            .Zip(Convert.ToString(n, 2))
            .All(p => p.First != p.Second);

}