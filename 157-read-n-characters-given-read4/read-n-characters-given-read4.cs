public class Solution : Reader4
{
    public int Read(char[] buf, int n)
    {
        var counter = 0;

        foreach (var chr in ReadChars().Take(n))
            buf[counter++] = chr;
        
        return counter;

        IEnumerable<char> ReadChars()
        {
            var buf4 = new char[4];

            while (Read4(buf4) is var len && len > 0)
                for (var i = 0; i < len; i++)
                    yield return buf4[i];
                
        }        
    }
}