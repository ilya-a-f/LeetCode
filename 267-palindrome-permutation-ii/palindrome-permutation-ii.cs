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

        if (mid.Length > 0)
            buffer[s.Length / 2] = mid[0];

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
                    prev = buffer[index] = buffer[^(index + 1)] = chars[i];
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