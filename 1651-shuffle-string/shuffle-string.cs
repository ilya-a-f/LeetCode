public class Solution
{
    public string RestoreString(string s, int[] indices)
    {
        var chars = s.ToCharArray();
        Array.Sort(indices, chars);
        return new string(chars);
    }
}