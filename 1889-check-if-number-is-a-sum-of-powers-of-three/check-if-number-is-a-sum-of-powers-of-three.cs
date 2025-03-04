public class Solution
{
    public bool CheckPowersOfThree(int n)
    {
        for (; n > 0; n /= 3)
            if (n % 3 == 2)
                return false;

        return true;
    }
}