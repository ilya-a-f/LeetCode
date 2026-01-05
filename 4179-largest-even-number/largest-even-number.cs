public class Solution
{
    public string LargestEven(string s) =>
        s[..(s.LastIndexOf('2') + 1)];
}