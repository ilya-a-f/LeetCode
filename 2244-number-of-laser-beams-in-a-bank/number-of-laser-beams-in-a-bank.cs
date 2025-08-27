public class Solution
{
    public int NumberOfBeams(string[] bank)
    {
        var prev = 0;
        var result = 0;

        foreach (var row in bank)
        {
            var devices = 0;

            foreach (var cell in row)
                devices += cell - '0';

            if (devices != 0)
            {
                result += prev * devices;
                prev = devices;
            }
        }

        return result;
    }
}