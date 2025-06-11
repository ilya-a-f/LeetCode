public class Solution
{
    public int MinPartitions(string n) =>
        (int)n.Max(char.GetNumericValue);
}