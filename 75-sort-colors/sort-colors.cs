public class Solution
{
    public void SortColors(int[] nums)
    {
        var low = 0;
        var high = nums.Length - 1;
        var curr = 0;

        while (curr <= high)
        {
            //Console.WriteLine(string.Join(",", nums));
            //Console.WriteLine($"low={low} curr={curr} hight={high} val={nums[curr]}");
            switch (nums[curr])
            {
                case 0:
                    Swap(curr++, low++);
                    break;

                case 1:
                    curr++;
                    break;

                case 2:
                    Swap(curr, high--);
                    break;
            }
        }

        void Swap(int i, int j)
        {
            //Console.WriteLine($"Swap {i} and {j}");
            (nums[i], nums[j]) = (nums[j], nums[i]);
        }
    }
}