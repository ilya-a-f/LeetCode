public class Solution
{
    public string[] Expand(string s)
    {
        var (letters, words) = Parse(s);
        var buffer = new char[letters.Count];
        var result = new List<string>(words);
        BuildWords(index: 0);

        if (result.Count != words)
            throw new Exception("error");
        return result.ToArray();

        void BuildWords(int index)
        {
            if (index == letters.Count)
            {
                result.Add(new string(buffer));
                return;
            }

            foreach (var letter in letters[index])
            {
                buffer[index] = letter;
                BuildWords(index + 1);
            }
        }

        static (List<List<char>>, int) Parse(string s)
        {
            var words = 1;
            var insideBraces = false;
            var letters = new List<List<char>>();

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

            return (letters, words);
        }
    }
}