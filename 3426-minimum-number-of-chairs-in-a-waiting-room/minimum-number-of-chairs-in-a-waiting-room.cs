public class Solution
{
    public int MinimumChairs(string s)
    {
        var result = 0;
        var current = 0;

        foreach (var c in s)
        {
            current = c switch
            {
                'E' => current + 1,
                'L' => current - 1,
            };

            result = Math.Max(result, current);
        }

        return result;
    }
}