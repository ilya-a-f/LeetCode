public class Solution
{
    public int LengthOfLastWord(string s) => s
        .Split()
        .Where(w => !string.IsNullOrEmpty(w))
        .DefaultIfEmpty(string.Empty)
        .Last().Length;
}