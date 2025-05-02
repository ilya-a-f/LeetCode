public class Solution
{
    public string PushDominoes(string dominoes)
    {
        var n = dominoes.Length;
        var result = dominoes.ToCharArray();
        var distanceL = new int[n];
        var distanceR = new int[n];

        for (var i = 0; i < n; i++)
        {
            if (dominoes[i] == 'R')
                distanceR[i] = 0;
            else if (dominoes[i] == 'L')
                distanceR[i] = int.MaxValue;
            else if (i > 0 && distanceR[i - 1] != int.MaxValue)
                distanceR[i] = distanceR[i - 1] + 1;
            else
                distanceR[i] = int.MaxValue;

            var j = n - i - 1;

            if (dominoes[j] == 'L')
                distanceL[j] = 0;
            else if (dominoes[j] == 'R')
                distanceL[j] = int.MaxValue;
            else if (i > 0 && distanceL[j + 1] != int.MaxValue)
                distanceL[j] = distanceL[j + 1] + 1;
            else
                distanceL[j] = int.MaxValue;
        }

        for (var i = 0; i < n; i++)
        {
            result[i] = distanceL[i].CompareTo(distanceR[i]) switch
            {
                  0 => '.',
                < 0 => 'L',
                > 0 => 'R',
            };
        }
        
        //Console.WriteLine(string.Join(",", distanceL));
        //Console.WriteLine(string.Join(",", distanceR));


        return new string(result);
    }
}