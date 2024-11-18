using static System.StringSplitOptions;

public class Solution
{
    public string ReverseWords(string s) =>
        string.Join(' ', s.Split(' ', RemoveEmptyEntries).Reverse());
}