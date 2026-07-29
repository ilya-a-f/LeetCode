public class Solution
{
    public string LargestTimeFromDigits(int[] arr)
    {
        var result = 0;
        Array.Sort(arr, (a, b) => b - a);
        if (!TryGenerate(index: 0, used: 0, time: 0))
            return string.Empty;

        var (hh, mm) = int.DivRem(result, 100);
        return $"{hh:d2}:{mm:d2}";

        bool TryGenerate(int index, int used, int time)
        {
            if (index == arr.Length)
            {
                var (hh, mm) = int.DivRem(time, 100);
                result = time;
                return hh <= 23 && mm <= 59;
            }

            for (var i = 0; i < arr.Length; i++)
            {
                if ((used & 1 << i) == 0)
                {
                    var nextUsed = used | 1 << i;
                    var nextTime = time * 10 + arr[i];
                    if (TryGenerate(index + 1, nextUsed, nextTime))
                        return true;
                }
            }

            return false;
        }
    }
}