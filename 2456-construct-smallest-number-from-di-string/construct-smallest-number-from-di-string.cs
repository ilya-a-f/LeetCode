public class Solution
{
    public string SmallestNumber(string pattern)
    {
        var n = pattern.Length;
        var result = new StringBuilder(n + 1);
        var picked = new bool['9' + 1];
        Search(0);
        return result.ToString();

        bool Search(int index)
        {
            if (index == n + 1)
                return true;

            var dir = index > 0 ? pattern[index - 1] : '~';

            for (var d = '1'; d <= '9'; d++)
                if (TryDigit(index, dir, d))
                    return true;

            return false;
        }

        bool TryDigit(int index, char dir, char d)
        {
            if (dir == 'I' && result[^1] > d ||
                dir == 'D' && result[^1] < d ||
                picked[d] == true)
                return false;

            picked[d] = true;
            result.Append(d);

            if (Search(index + 1))
                return true;

            picked[d] = false;
            result.Length -= 1;
            return false;
        }
    }
}