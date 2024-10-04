public class Solution
{
    public char KthCharacter(int k) =>
        (char)(int.PopCount(k - 1) + 'a');
}