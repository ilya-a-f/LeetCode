public class Solution
{
    public int LengthOfLastWord(string s) =>
        s.Split(' ', StringSplitOptions.RemoveEmptyEntries)[^1].Length;
}