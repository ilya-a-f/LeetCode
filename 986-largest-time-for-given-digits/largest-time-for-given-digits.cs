public class Solution
{
    public string LargestTimeFromDigits(int[] arr)
    {
        Array.Sort(arr, (a, b) => b - a);
        var buffer = new int[arr.Length];
        if (!TryGenerate(index: 0, used: 0))
            return string.Empty;

        return string.Format("{0}{1}:{2}{3}",
            buffer[0], buffer[1], buffer[2], buffer[3]);

        bool TryGenerate(int index, int used)
        {
            if (index == buffer.Length)
            {
                var hh = buffer[0] * 10 + buffer[1];
                var mm = buffer[2] * 10 + buffer[3];
                return hh <= 23 && mm <= 59;
            }

            for (var i = 0; i < buffer.Length; i++)
            {
                if ((used & 1 << i) == 0)
                {
                    buffer[index] = arr[i];

                    if (TryGenerate(index + 1, used | 1 << i))
                        return true;
                }
            }

            return false;
        }
    }
}