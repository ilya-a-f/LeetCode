public class Solution
{
    public IList<string> RemoveInvalidParentheses(string s)
    {
        var resultLength = 0;
        var result = new HashSet<string>();
        var buffer = new StringBuilder();
        Search(index: 0, balance: 0);
        return result.ToList();

        void Search(int index, int balance)
        {
            if (balance < 0)
                return;

            if (index == s.Length)
            {
                if (balance == 0)
                    AddResult();

                return;
            }

            if (char.IsLetter(s[index]))
            {
                buffer.Append(s[index]);
                Search(index + 1, balance);
                buffer.Length -= 1;
                return;
            }

            Search(index + 1, balance);

            balance += s[index] == '(' ? +1 : -1;
            buffer.Append(s[index]);
            Search(index + 1, balance);
            buffer.Length -= 1;
        }

        void AddResult()
        {
            if (resultLength < buffer.Length)
            {
                resultLength = buffer.Length;
                result.Clear();
            }

            if (resultLength == buffer.Length)
                result.Add(buffer.ToString());
        }
    }
}