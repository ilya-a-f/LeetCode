public class Solution
{
    public int MaxNumberOfBalloons(string text)
    {
        int b = 0, a = 0, l = 0, o = 0, n = 0;

        foreach (var c in text)
        {
            _ = c switch
            {
                'b' => b++,
                'a' => a++,
                'l' => l++,
                'o' => o++,
                'n' => n++,
                _   => 0,
            };
        }

        l /= 2;
        o /= 2;

        return new[] { b, a, l, o, n }.Min();
    }
}