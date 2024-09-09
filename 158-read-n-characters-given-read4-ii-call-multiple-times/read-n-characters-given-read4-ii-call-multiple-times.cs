public class Solution : Reader4
{
    IEnumerator<char> enumerator;

    public int Read(char[] buf, int n)
    {
        var counter = 0;
        enumerator ??= ReadInternal().GetEnumerator();

        while (counter < n && enumerator.MoveNext())
            buf[counter++] = enumerator.Current;

        return counter;

        IEnumerable<char> ReadInternal()
        {
            var buf4 = new char[4];

            while (Read4(buf4) is int len && len > 0)
                for (var i = 0; i < len; i++)
                    yield return buf4[i];
        }
    }
}