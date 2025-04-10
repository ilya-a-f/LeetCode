public class Solution
{
    public bool CanAliceWin(int n, int rem = 10) =>
        n >= rem && !CanAliceWin(n - rem, rem - 1);
}