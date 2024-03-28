public class Solution
{
    public int CountPairs(IList<int> nums, int target)
    {
        return CountPairs(nums.Order().ToArray(), result: 0);
            
        int CountPairs(Span<int> arr, int result) =>
            (arr.Length, arr[0] + arr[^1]) switch
            {
                (1, _) => result,
                (_, var sum) when sum >= target => CountPairs(arr[..^1], result),
                (_, var sum) => CountPairs(arr[1..], result + arr.Length - 1),
            };                
    }
}