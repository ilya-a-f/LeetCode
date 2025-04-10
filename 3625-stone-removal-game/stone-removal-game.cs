public class Solution
{
    public bool CanAliceWin(int n, int remove = 10) =>
        n < remove ? false : !CanAliceWin(n - remove, remove - 1);
}