public class Solution
{
    public int PassThePillow(int n, int time)
    {
        var i = 1;

        while (time > 0)
        {
            while (i < n && time --> 0) i++;
            while (i > 1 && time --> 0) i--;
        }

        return i;
    }
}