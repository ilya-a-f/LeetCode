public class Solution
{
    public int MinNumberOfHours(int initialEnergy, int initialExperience, int[] energy, int[] experience)
    {
        var minNrg = 0;
        var minExp = 0;
        var curNrg = initialEnergy;
        var curExp = initialExperience;

        foreach (var (nrg, exp) in energy.Zip(experience))
        {
            minNrg = Math.Max(minNrg, nrg - curNrg + 1);
            minExp = Math.Max(minExp, exp - curExp + 1);
            curNrg -= nrg;
            curExp += exp;
        }

        //Console.WriteLine($"{minNrg} {minExp}");

        return Math.Max(0, minNrg) + Math.Max(0, minExp);
    }
}