public class Solution
{
    public string ProcessStr(string s)
    {
        var buffer = new List<char>();

        foreach (var c in s)
        {
            switch (c)
            {
                case '*' when buffer.Count > 0:
                    buffer.RemoveAt(buffer.Count - 1);
                    break;

                case '#':
                    buffer.AddRange(buffer);
                    break;

                case '%':
                    buffer.Reverse();
                    break;

                case var _ when char.IsLetter(c):
                    buffer.Add(c);
                    break;
            }
        }

        return string.Concat(buffer);
    }
}