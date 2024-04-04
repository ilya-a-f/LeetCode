public class Solution
{
    public int MaxDepth(string s, int count = 0) =>
        s.Max(c => count += c switch
        {
            '(' => +1,
            ')' => -1,
             _  =>  0,
        });
}