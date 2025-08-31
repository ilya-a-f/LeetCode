public class Solution
{
    public string SortVowels(string s)
    {
        var vowels = new List<char>();
        var indices = new List<int>();

        for (var i = 0; i < s.Length; i++)
        {
            if ("aeiouAEIOU".Contains(s[i]))
            {            
                indices.Add(i);
                vowels.Add(s[i]);
            }
        }

        vowels.Sort();
        var buffer = s.ToCharArray();

        for (var i = 0; i < vowels.Count; i++)
        {
            var index = indices[i];
            buffer[index] = vowels[i];
        }

        return new string(buffer);
    }
}