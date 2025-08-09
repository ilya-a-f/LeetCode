public class Solution
{
    public int MinFlips(string s)
    {
        var result = int.MaxValue;
        var window1 = new Window(s, '0');
        var window2 = new Window(s, '1');

        for (var i = 0; i < s.Length * 2; i++)
        {
            window1.Expand(i);
            window2.Expand(i);

            if (i - s.Length >= 0)
            {
                window1.Shrink(i - s.Length);
                window2.Shrink(i - s.Length);
            }

            if (i - s.Length + 1 >= 0)
            {
                result = Math.Min(result, window1.Result);
                result = Math.Min(result, window2.Result);
            }

            window1.Next();
            window2.Next();
        }

        return result;
    }
}

public class Window(string s, char next)
{
    int flips;

    public void Expand(int i)
    {
        if (s[i % s.Length] != next)
            flips += 1;
    }

    public void Shrink(int i)
    {
        if (int.IsOddInteger(s.Length) && s[i] == next)
            flips -= 1;
                    
        if (int.IsEvenInteger(s.Length) && s[i] != next)
            flips -= 1;
    }

    public int Result => flips;

    public void Next() => next = next == '0' ? '1' : '0';
}