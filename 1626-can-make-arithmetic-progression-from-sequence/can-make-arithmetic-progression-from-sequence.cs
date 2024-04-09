public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        Array.Sort(arr);
        return arr.Zip(arr.Skip(1)).All(p => p.Second - p.First == arr[1] - arr[0]);
    }
}