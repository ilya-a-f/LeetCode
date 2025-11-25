public class Solution
{
    public string MajorityFrequencyGroup(string s) => new string(s
        .GroupBy(c => c)
        .GroupBy(g => g.Count(), g => g.Key)
        .MaxBy(g => (g.Count(), g.Key))
        .ToArray());
}