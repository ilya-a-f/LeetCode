public class Solution
{
    public string CapitalizeTitle(string title) =>
        string.Join(" ", title.Split().Select(word => word.Length switch
        {
            1 or 2 => word.ToLower(),
            _ => char.ToUpper(word[0]) + word[1..].ToLower(),
        }));
}