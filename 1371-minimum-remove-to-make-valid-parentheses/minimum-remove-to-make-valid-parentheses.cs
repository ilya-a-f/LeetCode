public class Solution
{
    public string MinRemoveToMakeValid(string s)
    {
        var parentheses = new List<char>();
        var balance = 0;

        foreach (var c in s)
        {
            if (char.IsLetter(c))
                continue;

            balance += c switch
            {
                '(' => +1,
                ')' => -1,
            };

            if (balance >= 0)
                parentheses.Add(c);
            else
                balance = 0;
        }

        for (var i = parentheses.Count - 1; i >= 0 && balance > 0; i--)
        {
            if (parentheses[i] == '(')
            {
                parentheses[i] = '*';
                balance -= 1;
            }
        }

        var result = new StringBuilder();
        var index = 0;

        foreach (var c in s)
        {
            if (char.IsLetter(c))
            {
                result.Append(c);
                continue;
            }

            var p = parentheses.ElementAtOrDefault(index);

            if (c == '(' && p == '*')
            {
                index += 1;
                continue;
            }

            if (c == p)
            {
                result.Append(parentheses[index++]);
                continue;
            }
        }

        return result.ToString();
    }
}