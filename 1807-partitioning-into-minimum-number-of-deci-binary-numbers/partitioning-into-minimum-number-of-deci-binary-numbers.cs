public class Solution
{
    public int MinPartitions(string n) => n.ToString().Max(c => c - '0');
}