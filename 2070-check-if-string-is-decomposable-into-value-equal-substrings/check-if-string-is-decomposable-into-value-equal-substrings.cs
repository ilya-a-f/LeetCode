public class Solution
{
    public bool IsDecomposable(string s)
    {
        var found2 = false;

        foreach (var len in Decompose(s))
        {
            Console.WriteLine(len);
            if (len % 3 == 1)
                return false;
            
            if (len % 3 == 2)
            {
                if (!found2)
                    found2 = true;
                else
                    return false;
            }
        }

        return found2;

        IEnumerable<int> Decompose(string s)
        {
            var len = 1;
            var pre = s[0];

            for (var i = 1; i < s.Length; i++)
            {
                if (s[i] != pre)
                    yield return len;
                
                len = s[i] == pre ? len + 1 : 1;
                pre = s[i];
            }

            yield return len;
        }
    }
}