public class Solution
{
    public IList<string> RemoveInvalidParentheses(string s)
    {
        var result = new HashSet<string>();
        var buffer = new StringBuilder();

        // Precompute exactly how many '(' and ')' are structurally misplaced (O(n) single pass)
        int leftRem = 0, rightRem = 0;
        foreach (var c in s)
        {
            if (c == '(') leftRem++;
            else if (c == ')')
            {
                if (leftRem > 0) leftRem--;
                else rightRem++;
            }
        }

        Search(index: 0, balance: 0, leftRem, rightRem);
        return result.ToList();

        void Search(int index, int balance, int leftRem, int rightRem)
        {
            if (index == s.Length)
            {
                // No need to track max length anymore: valid only when both removal budgets are exactly used up
                if (balance == 0 && leftRem == 0 && rightRem == 0)
                    result.Add(buffer.ToString());

                return;
            }

            if (balance < 0)
                return;

            if (char.IsLetter(s[index]))
            {
                buffer.Append(s[index]);
                Search(index + 1, balance, leftRem, rightRem);
                buffer.Length -= 1;
                return;
            }

            if (s[index] == '(')
            {
                // Prune: only explore discarding '(' if we still have budget to remove one
                if (leftRem > 0)
                    Search(index + 1, balance, leftRem - 1, rightRem);

                buffer.Append(s[index]);
                Search(index + 1, balance + 1, leftRem, rightRem);
                buffer.Length -= 1;
            }
            else
            {
                // Prune: only explore discarding ')' if we still have budget to remove one
                if (rightRem > 0)
                    Search(index + 1, balance, leftRem, rightRem - 1);

                buffer.Append(s[index]);
                Search(index + 1, balance - 1, leftRem, rightRem);
                buffer.Length -= 1;
            }
        }
    }
}