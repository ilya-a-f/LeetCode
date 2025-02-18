public class Solution
{
    public string SmallestNumber(string pattern)
    {
        var n = pattern.Length;
        var result = new List<int>(n + 1);
        var picked = new bool[10];
        Search(0);
        return string.Concat(result);

        bool Search(int index)
        {
            if (index == n + 1)
                return true;
            
            for (var d = 1; d <= 9; d++)
            {
                if (picked[d])
                    continue;
                
                var canUse = index == 0 || pattern[index - 1] switch
                {
                    'I' => result[^1] < d,
                    'D' => result[^1] > d,
                };

                if (canUse)
                {
                    picked[d] = true;
                    result.Add(d);
                    if (Search(index + 1))
                        return true;
                    picked[d] = false;
                    result.RemoveAt(result.Count - 1);
                }
            }

            return false;
        }
    }
}