public class Solution
{
    public bool CheckString(string s) =>
    (
        s.IndexOf('b'),
        s.LastIndexOf('a')
    )
    switch    
    {
        (-1, _) or (-1, _) => true,
        (var a, var b) => a > b,
    };
}