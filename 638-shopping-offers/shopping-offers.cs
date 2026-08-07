public class Solution
{
    public int ShoppingOffers(
        IList<int> price, IList<IList<int>> special, IList<int> needs)
    {
        var n = price.Count;
        return Search(index: 0, payment: 0);

        int Search(int index, int payment)
        {
            if (index == special.Count)
            {
                for (var i = 0; i < n; i++)
                    payment += needs[i] * price[i];

                return payment;
            }

            var valid = true;
            var result = int.MaxValue;

            for (var j = 0; j < n; j++)
                valid &= ((needs[j] -= special[index][j]) >= 0);

            if (valid)
                result = Math.Min(result, Search(index, payment + special[index][n]));

            for (var j = 0; j < n; j++)
                needs[j] += special[index][j];

            result = Math.Min(Search(index + 1, payment), result);
            return result;
        }
    }
}