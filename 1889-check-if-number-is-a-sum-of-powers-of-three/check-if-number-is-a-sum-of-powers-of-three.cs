public class Solution
{
    public bool CheckPowersOfThree(int n)
    {
        while (n > 0)
        {
            (n, var rem) = int.DivRem(n, 3);
            if (rem == 2)
                return false;
        }

        return true;        
    }
}