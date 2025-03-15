public class Solution
{
    public bool CanPermutePalindrome(string s) =>
        s.GroupBy(c => c).Sum(gr => gr.Count() % 2) <= 1;
}