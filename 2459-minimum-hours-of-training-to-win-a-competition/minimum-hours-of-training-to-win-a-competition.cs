public class Solution
{
    public int MinNumberOfHours(int initialEnergy, int initialExperience, int[] energy, int[] experience)
    {
        var needNrg = 0;
        var needExp = 0;

        foreach (var (nrg, exp) in energy.Zip(experience))
        {
            needExp = Math.Max(needExp, exp - initialExperience + 1);
            needNrg = Math.Max(needNrg, nrg - initialEnergy + 1);
            initialExperience += exp;
            initialEnergy -= nrg;
        }

        return needNrg + needExp;
    }
}