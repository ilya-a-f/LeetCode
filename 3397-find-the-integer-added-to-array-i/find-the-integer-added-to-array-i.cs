public class Solution
{
    public int AddedInteger(int[] nums1, int[] nums2)
    {
        var num1 = nums1.GroupBy(num => num).MaxBy(gr => (gr.Count(), gr.Key)).Key;
        var num2 = nums2.GroupBy(num => num).MaxBy(gr => (gr.Count(), gr.Key)).Key;

        return num2 - num1;  
    }
}