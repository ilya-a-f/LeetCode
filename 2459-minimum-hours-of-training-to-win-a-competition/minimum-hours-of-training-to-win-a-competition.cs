public class Solution
{
    public int MinNumberOfHours(int initNrg, int initExp, int[] nrg, int[] exp)
    {
        var needExp = 0;
        var needNrg = 0;

        for (var i = 0; i < exp.Length; i++)
        {
            needExp = Math.Max(needExp, exp[i] - initExp + 1);
            needNrg = Math.Max(needNrg, nrg[i] - initNrg + 1);
            initExp += exp[i];
            initNrg -= nrg[i];
        }

        return needExp + needNrg;
    }
}