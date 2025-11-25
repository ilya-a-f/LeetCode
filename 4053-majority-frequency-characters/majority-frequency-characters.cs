public class Solution
{
    public string MajorityFrequencyGroup(string s)
    {
        return string.Concat(s
            .GroupBy(c => c)
            .GroupBy(g => g.Count())
            .MaxBy(g => (g.Count(), g.Key))
            .Select(g => g.Key));

    }
}