public class Solution
{
    public bool CheckValidString(string s)
    {
        var cache = new Dictionary<(int, int), bool>();
        return CheckValidString(index: 0, balance: 0);

        bool CheckValidString(int index, int balance)
        {
            if (balance < 0)
                return false;

            if (index == s.Length)
                return balance == 0;

            var key = (index, balance);
            if (cache.TryGetValue(key, out var result))
                return result;

            if (s[index] == '*' && CheckValidString(index + 1, balance))
                return true;

            if (s[index] == '*' && CheckValidString(index + 1, balance + 1))
                return true;
            
            if (s[index] == '*' && CheckValidString(index + 1, balance - 1))
                return true;

            if (s[index] == '(' && CheckValidString(index + 1, balance + 1))
                return true;

            if (s[index] == ')' && CheckValidString(index + 1, balance - 1))
                return true;

            return cache[key] = false;
        }
        
    }
}