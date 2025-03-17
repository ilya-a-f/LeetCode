public class Solution
{
    public bool DivideArray(int[] nums) =>
        nums.GroupBy(num => num, (_, gr) => gr.Count()).All(int.IsEvenInteger);
}