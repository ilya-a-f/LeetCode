public class Solution
{
    public string SmallestNumber(string pattern)
    {
        var n = pattern.Length;
        var result = new StringBuilder(n + 1);
        var picked = new bool['9' + 1];

        if (!Search(index: 0))
            throw new Exception("Result not found!");

        return result.ToString();

        bool Search(int index)
        {
            if (index == n + 1)
                return true;

            for (var num = '1'; num <= '9'; num++)
            {
                if (picked[num])
                    continue;

                if (index > 0 && pattern[index - 1] == 'I' && result[^1] > num)
                    continue;

                if (index > 0 && pattern[index - 1] == 'D' && result[^1] < num)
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