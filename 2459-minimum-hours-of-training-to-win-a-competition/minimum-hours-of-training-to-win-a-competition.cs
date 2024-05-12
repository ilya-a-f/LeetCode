public class Solution
{
    public int MinNumberOfHours(int initialEnergy, int initialExperience, int[] energy, int[] experience)
    {
        var needExp = 0;
        var needNrg = 0;

        for (var i = 0; i < experience.Length; i++)
        {
            needExp = Math.Max(needExp, experience[i] - initialExperience + 1);
            needNrg = Math.Max(needNrg, energy[i] - initialEnergy + 1);
            initialExperience += experience[i];
            initialEnergy -= energy[i];
        }

        return needExp + needNrg;
    }
}