public class Solution
{
    public bool CanAliceWin(int n, int rem = 10) =>
        n < rem ? false : !CanAliceWin(n - rem, rem - 1);
}