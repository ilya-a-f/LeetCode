public class Solution
{
    public bool CheckIfExist(int[] arr)
    {
        var nums = new HashSet<int>();

        foreach (var num in arr)
        {
            if (int.IsEvenInteger(num) && nums.Contains(num / 2))
                return true;

            if (nums.Contains(num * 2))
                return true;

            nums.Add(num);
        }

        return false;
    }
}