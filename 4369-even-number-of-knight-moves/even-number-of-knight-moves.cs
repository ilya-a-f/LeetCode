public class Solution
{
    public bool CanReach(int[] start, int[] target) =>
        (start[0] + start[1]) % 2 == (target[0] + target[1]) % 2;
}