public class Solution
{
    HashSet<int> set = new();

    public int MinOperations(IList<int> nums, int k) => nums
        .Reverse()
        .TakeWhile(
            num => set.Count < k && (num > k || set.Add(num) || true)
            /*
            var res = set.Count < k;
            if (num <= k) set.Add(num);
            return res;
            */
        )
        .Count();

        //            .TakeWhile(

}