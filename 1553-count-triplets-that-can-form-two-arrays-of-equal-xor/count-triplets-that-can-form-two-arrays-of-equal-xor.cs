public class Solution
{    
    public int CountTriplets(int[] arr)
    {
        var prefix = new int[arr.Length + 1];
        for (var i = 0; i < arr.Length; i++)
            prefix[i + 1] = prefix[i] ^ arr[i];

        //Console.WriteLine(string.Join(", ", prefix));

        var result = 0;

        for (var i = 0; i < prefix.Length - 1; i++)
        for (var j = i + 1; j < prefix.Length; j++)
        {
            if ((prefix[i] ^ prefix[j]) == 0)
            {
                //Console.WriteLine($"i={i} j={j}");
                result += j - i - 1;
            }
        }
        
        return result;        
    }
}