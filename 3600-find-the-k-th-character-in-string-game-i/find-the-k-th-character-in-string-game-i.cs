public class Solution
{
    public char KthCharacter(int k)
    {
        k -= 1;
        var chr = 0;
        var path = Convert.ToString(k, 2);
        
        foreach (var p in path)
        {
            if (p == '1')
                chr += 1;
        }

        return (char)(chr + 'a');
    }
}