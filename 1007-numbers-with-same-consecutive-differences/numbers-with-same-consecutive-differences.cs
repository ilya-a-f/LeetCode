public class Solution
{
    public int[] NumsSameConsecDiff(int n, int k)
    {
        var result = new List<int>();
        var buffer = new int[n];

        for (var i = 1; i <= 9; i++)
        {
            buffer[0] = i;
            Search(index: 1);
        }

        return result.ToArray();

        void Search(int index)
        {
            if (index == n)
            {
                result.Add(GetResult());
                return;
            }

            TryValue(buffer[index - 1] + k, index);

            if (k != 0)
                TryValue(buffer[index - 1] - k, index);
        }

        void TryValue(int value, int index)
        {
            if (0 <= value && value <= 9)
            {
                buffer[index] = value;
                Search(index + 1);
            }
        }

        int GetResult()
        {
            var num = 0;

            for (var i = 0; i < n; i++)
                num = num * 10 + buffer[i];
            
            return num;
        }
    }
}