public class Solution
{
    public int MaxDepth(string s)
    {
        var depth = 0;
        var result = 0;

        foreach (var c in s)
        {
            depth += c switch
            {
                '(' => +1,
                ')' => -1,
                 _  =>  0,
            };

            result = Math.Max(result, depth);
        }

        return result;
    }
}