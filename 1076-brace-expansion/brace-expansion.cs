public class Solution
{
    public string[] Expand(string s)
    {
        var letters = Parse(s);
        var n = letters.Count;
        var buffer = new char[n];
        var result = new List<string>();
        BuildWords(index: 0);
        return result.ToArray();

        void BuildWords(int index)
        {
            if (index == n)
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

        List<List<char>> Parse(string s)
        {
            var letters = new List<List<char>>();
            var insideBraces = false;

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
                        insideBraces = false;
                        break;
                
                    case var _ when char.IsLetter(c) && insideBraces:
                        letters[^1].Add(c);                    
                        break;
                
                    case var _ when char.IsLetter(c) && !insideBraces:
                        letters.Add(new());
                        letters[^1].Add(c);
                        break;
                
                    default:
                        throw new Exception("Invalid input");
                }
            }

            foreach (var list in letters)
                list.Sort();

            return letters;
        }
    }
}