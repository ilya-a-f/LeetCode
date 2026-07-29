public class Solution
{
    public string LargestTimeFromDigits(int[] arr)
    {
        Array.Sort(arr, (a, b) => b - a);
        var buffer = new int[arr.Length];
        var used = new bool[arr.Length];
        if (!TryGenerate(index: 0))
            return string.Empty;

        return string.Format("{0}{1}:{2}{3}",
            buffer[0], buffer[1], buffer[2], buffer[3]);

        bool TryGenerate(int index)
        {
            if (index == buffer.Length)
            {
                var hh = buffer[0] * 10 + buffer[1];
                var mm = buffer[2] * 10 + buffer[3];
                return hh <= 23 && mm <= 59;
            }

            for (var i = 0; i < buffer.Length; i++)
            {
                if (!used[i])
                {
                    used[i] = true;
                    buffer[index] = arr[i];

                    if (TryGenerate(index + 1))
                        return true;

                    used[i] = false;
                }
            }

            return false;
        }
    }
}