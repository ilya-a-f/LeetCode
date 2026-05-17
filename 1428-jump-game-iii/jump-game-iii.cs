public class Solution
{
    private bool[] visited;

    public bool CanReach(int[] arr, int i)
    {
        visited ??= new bool[arr.Length];

        if (i < 0 || i >= arr.Length)
        {
            return false;
        }

        if (arr[i] == 0)
        {
            return true;
        }

        if (visited[i] == true)
        {
            return false;
        }

        visited[i] = true;
        return CanReach(arr, i - arr[i]) || CanReach(arr,  i + arr[i]);
    }
}