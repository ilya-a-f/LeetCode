public class Solution
{
    public int MaxDepth(string s, int depth = 0) => s.Max(c => c switch
    {
        '(' => ++depth,
        ')' => --depth,
            _ => depth,
    });        
}