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

        var result = new List<string>();
        var buffer = new char[s.Length];
        var picked = new bool[chars.Length];
        buffer[s.Length / 2] = mid.FirstOrDefault();

        Search(index: 0);
        return result;

        void Search(int index)
        {
            if (index == chars.Length)
            {
                result.Add(new string(buffer));
                return;
            }

            char? prev = null;

            for (var i = 0; i < chars.Length; i++)
            {
                if (prev != chars[i] && !picked[i])
                {
                    picked[i] = true;
                    prev = chars[i];
                    buffer[index] = chars[i];
                    buffer[^(index + 1)] = chars[i];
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