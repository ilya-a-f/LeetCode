public class Solution
{
    public string SmallestNumber(string pattern)
    {
        pattern = '~' + pattern;
        var n = pattern.Length;
        var result = new StringBuilder(n);
        var picked = new bool['9' + 1];

        if (!Search(index: 0))
            throw new Exception("Result not found!");

        return result.ToString();

        bool Search(int index)
        {
            if (index == n)
                return true;

            for (var num = '1'; num <= '9'; num++)
            {
                if (pattern[index] == 'I' && result[^1] > num ||
                    pattern[index] == 'D' && result[^1] < num ||
                    picked[num] == true)
                    continue;

                picked[num] = true;
                result.Append(num);

                if (Search(index + 1))
                    return true;

                picked[num] = false;
                result.Length -= 1;
            }

            return false;
        }
    }
}