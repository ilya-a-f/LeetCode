public class Solution
{
    public bool CheckPowersOfThree(int n) =>
        n == 0 || n > 0 && n % 3 != 2 && CheckPowersOfThree(n / 3);
}