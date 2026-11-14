public class Solution
{
    public bool CheckIfCanBreak(string s1, string s2)
    {
        var buf1 = s1.ToCharArray();
        var buf2 = s2.ToCharArray();

        Array.Sort(buf1);
        Array.Sort(buf2);

        var allGT = true;
        var allLT = true;

        for (var i = 0; i < s1.Length && (allGT || allLT); i++)
        {
            allGT &= buf1[i] >= buf2[i];
            allLT &= buf1[i] <= buf2[i];
        }

        return allGT || allLT;
    }
}