public class Solution
{
    public int FindSpecialInteger(int[] arr)
    {
        for (var i = 0; i < arr.Length; i++)
        {
            var j = i + arr.Length / 4;

            if (arr[i] == arr[j])
            {
                return arr[i];
            }
        }

        throw new Exception("Unreachable code");        
    }
}