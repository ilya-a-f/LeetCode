public class Solution
{
    public int MinPartitions(string n) => (int)n.Max(c => c - '0');
}