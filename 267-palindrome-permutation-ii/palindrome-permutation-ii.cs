public class Solution
{
    public IList<string> GeneratePalindromes(string s)
    {
        var mid = GetCharsWithOddFrequency(s);
        if (mid.Length > 1)
            return [];

        var chars = s.Order()
            .Where((c, i) => int.IsOddInteger(i))
            .ToArray();

        var picked = new bool[s.Length / 2];
        var buffer = new char[s.Length];
        if (mid.Any())
            buffer[s.Length / 2] = mid[0];

        var result = new List<string>();
        Search(index: 0);
        return result;

        void Search(int index)
        {
            if (index == chars.Length)
            {
                result.Add(new string(buffer));
                return;
            }

            for (int prev = 0, i = 0; i < chars.Length; i++)
            {
                if (prev != chars[i] && !picked[i])
                {
                    prev = chars[i];
                    picked[i] = true;
                    buffer[index] = buffer[^(index + 1)] = chars[i];
                    Search(index + 1);
                    picked[i] = false;
                }
            }
        }

        char[] GetCharsWithOddFrequency(string s)
        {
            var set = new HashSet<char>();
            s.All(c => set.Add(c) || set.Remove(c));
            return set.ToArray();
        }
    }
}