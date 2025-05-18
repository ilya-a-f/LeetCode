public class Solution
{
    public int[] MinOperations(string boxes)
    {
        var l2r = (Balls: 0, Indxs: 0);
        var r2l = (Balls: 0, Indxs: 0);
        var result = new int[boxes.Length];

        for (var i = 0; i < boxes.Length; i++)
        {
            var j = boxes.Length - i - 1;

            result[i] += i * l2r.Balls - l2r.Indxs;
            result[j] += i * r2l.Balls - r2l.Indxs;

            if (boxes[i] == '1')
            {
                l2r.Balls += 1;
                l2r.Indxs += i;
            }

            if (boxes[j] == '1')
            {
                r2l.Balls += 1;
                r2l.Indxs += i;
            }
        }

        return result;
    }
}