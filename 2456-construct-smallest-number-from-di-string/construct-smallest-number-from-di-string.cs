public class Solution
{
    public string SmallestNumber(string pattern)
    {
        pattern = '~' + pattern;
        var n = pattern.Length;
        var result = new StringBuilder(n);
        var picked = new bool['9' + 1];

        if (!Search())
            throw new Exception("Result not found!");

        return result.ToString();

        bool Search(int i = 0)
        {
            if (i == n)
                return true;

            for (var num = '1'; num <= '9'; num++)
            {
                if (picked[num])
                    continue;

                if (pattern[i] == 'I' && num > result[i - 1] ||
                    pattern[i] == 'D' && num < result[i - 1] ||
                    pattern[i] == '~')
                {
                    picked[num] = true;
                    result.Append(num);

                    if (Search(i + 1))
                        return true;

                    picked[num] = false;
                    result.Length -= 1;
                }
            }

            return false;
        }
    }
}