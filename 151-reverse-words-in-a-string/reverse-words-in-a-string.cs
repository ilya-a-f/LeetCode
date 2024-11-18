public class Solution
{
    public string ReverseWords(string s) =>
        string.Join(' ', s.Split().Where(w => !string.IsNullOrWhiteSpace(w)).Reverse());
}