public class Solution
{
    public bool ValidMountainArray(int[] arr) =>
        arr.Length >= 3 &&
        arr[ 0] < arr[ 1] &&
        arr[^2] > arr[^1] &&
       !arr.Skip(1).Zip(arr)
            .SkipWhile(p => p.First > p.Second)
            .SkipWhile(p => p.First < p.Second)
            .Any();
}