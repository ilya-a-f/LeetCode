public class Solution
{
    static int[] primeDivisors = PrimeDivisors(10);

    public int MaxLength(int[] nums)
    {
        var result = 2;
        var divisors = 0;

        for (int end = 0, beg = 0; end < nums.Length; end++)
        {
            var curr = primeDivisors[nums[end]];
            while ((divisors & curr) != 0)
                divisors ^= primeDivisors[nums[beg++]];

            divisors |= curr;
            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }

    static int[] PrimeDivisors(int max)
    {
        var divisors = new int[max + 1];

        for (var i = 0; i <= 10; i++)
            foreach (var div in primeDivisorsDict(i))
                divisors[i] |= 1 << div;

        return divisors;

        int[] primeDivisorsDict(int n) => n switch
        {
            0 =>  [],
            1 =>  [],
            2 =>  [2],
            3 =>  [3],
            4 =>  [2, 2],
            5 =>  [5],
            6 =>  [2, 3],
            7 =>  [7],
            8 =>  [2, 2, 2],
            9 =>  [3, 3, 3],
            10 => [2, 5],
        };
    }


}