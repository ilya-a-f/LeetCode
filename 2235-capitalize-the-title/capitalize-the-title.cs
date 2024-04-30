public class Solution
{
    public string CapitalizeTitle(string title) => string.Join(" ",
        title.Split().Select(word => word.Length switch
        {
            0 => string.Empty,
            1 or 2 => word.ToLower(),
            >= 3 => word[..1].ToUpper() + word[1..].ToLower(),
        }));
}