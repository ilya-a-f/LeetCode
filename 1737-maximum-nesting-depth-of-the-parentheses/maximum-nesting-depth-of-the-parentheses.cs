public class Solution
{
    public int MaxDepth(string s, int n = 0) =>
        s.Max(c => c switch
        {
            '(' => n += 1,
            ')' => n -= 1,
             _  => n,
        });
}