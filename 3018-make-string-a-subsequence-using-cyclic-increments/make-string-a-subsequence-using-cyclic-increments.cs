public class Solution
{
    public bool CanMakeSubsequence(string str1, string str2)
    {
        var i1 = 0;
        var i2 = 0;

        while (i1 < str1.Length && i2 < str2.Length)
        {
            if (str1[i1] == str2[i2])
            {
                i1 += 1;
                i2 += 1;
                continue;
            }
            
            if (str1[i1] != 'z' && str1[i1] + 1 == str2[i2])
            {
                i1 += 1;
                i2 += 1;
                continue;
            }

            if (str1[i1] == 'z' && str2[i2] == 'a')
            {
                i1 += 1;
                i2 += 1;
                continue;
            }

            i1 += 1;
        }

        return i2 == str2.Length;
    }
}