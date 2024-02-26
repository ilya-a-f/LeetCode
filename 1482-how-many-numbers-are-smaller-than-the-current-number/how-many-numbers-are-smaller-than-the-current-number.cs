public class Solution {
    public int[] SmallerNumbersThanCurrent(int[] nums) 
    {
        var m=-1;
        var dict = new Dictionary<int,int>(); 

        var ls = nums.OrderBy(x=>x).ToList();

        foreach(var i in ls) dict.TryAdd(i,++m);  

        return nums.Select(x=>dict[x]).ToArray();
    }
}