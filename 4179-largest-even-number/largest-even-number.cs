public class Solution
{
    public string LargestEven(string s) =>
        s.Substring(0, s.LastIndexOf('2') + 1);
}