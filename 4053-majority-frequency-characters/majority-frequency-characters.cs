public class Solution
{
    public string MajorityFrequencyGroup(string s) => s
            .GroupBy(c => c)
            .GroupBy(g => g.Count(), g => g.Key)
            .MaxBy(g => (g.Count(), g.Key))
            .Aggregate("", (a, c) => a + c);
}