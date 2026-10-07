public class Solution
{
    public IList<string> RemoveInvalidParentheses(string s)
    {
        var resultLength = 0;
        var result = new HashSet<string>();
        var n = s.Length;
        var len = 1 << n;
        var arr = new int[len];
        
        for (var i = 0; i < arr.Length; i++)
            arr[i] = i;

        var buffer = new StringBuilder();
        Search(index: 0, balance: 0);
        return result.ToList();

        void Search(int index, int balance)
        {
            if (index == s.Length)
            {
                if (balance == 0)
                    CollectResult();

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

            balance += s[index] switch
            {
                '(' => +1,
                ')' => -1,
            };

            if (balance >= 0)
            {
                buffer.Append(s[index]);
                Search(index + 1, balance);
                buffer.Length -= 1;
            }
        }

        void CollectResult()
        {
            if (resultLength < buffer.Length)
            {
                resultLength = buffer.Length;
                result.Clear();
            }

            if (resultLength == buffer.Length)
            {
                result.Add(buffer.ToString());
            }
        }
    }
}