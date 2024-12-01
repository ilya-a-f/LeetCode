public class Solution
{
    public bool CheckIfExist(int[] arr)
    {
        Array.Sort(arr);
        return arr.Count(a => a == 0) > 1 ||
            arr.Any(a => a != 0 && Array.BinarySearch(arr, a * 2) >= 0);
    }
}