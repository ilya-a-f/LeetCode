public class Solution
{
    public string LargestEven(string s)
    {
        var i = s.LastIndexOf('2') + 1;
        return s.Substring(0, i);
    }
}