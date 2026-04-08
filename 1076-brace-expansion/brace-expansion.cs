public class Solution
{
    public string[] Expand(string s)
    {
        var letters = Parse(s, out var words);
        var buffer = new char[letters.Count];
        var result = new string[words];
        var resultIndex = 0;
        BuildWords(index: 0);
        return result.ToArray();

        void BuildWords(int index)
        {
            if (index == letters.Count)
            {
                result[resultIndex++] = new string(buffer);
                return;
            }

            foreach (var letter in letters[index])
            {
                buffer[index] = letter;
                BuildWords(index + 1);
            }
        }

        static List<List<char>> Parse(string s, out int words)
        {
            var letters = new List<List<char>>();
            var insideBraces = false;
            words = 1;

            foreach (var c in s)
            {
                switch (c)
                {
                    case ',':
                        continue;

                    case '{':
                        insideBraces = true;
                        letters.Add(new());
                        break;

                    case '}':
                        words *= letters[^1].Count;
                        insideBraces = false;
                        letters[^1].Sort();
                        break;

                    case var _ when insideBraces:
                        letters[^1].Add(c);
                        break;

                    case var _ when !insideBraces:
                        letters.Add([c]);
                        break;
                }
            }

            return letters;
        }
    }
}