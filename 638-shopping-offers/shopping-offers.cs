public class Solution
{
    public int ShoppingOffers(
        IList<int> price, IList<IList<int>> special, IList<int> needs)
    {
        var n = price.Count;
        var result = int.MaxValue;
        Search(index: 0, payment: 0);
        return result;

        void Search(int index, int payment)
        {
            if (index == special.Count)
            {
                for (var i = 0; i < n; i++)
                    payment += needs[i] * price[i];

                result = Math.Min(result, payment);
                return;
            }

            var valid = true;

            for (var j = 0; j < n; j++)
                valid &= ((needs[j] -= special[index][j]) >= 0);

            if (valid)
                Search(index, payment + special[index][n]);

            for (var j = 0; j < n; j++)
                needs[j] += special[index][j];

            Search(index + 1, payment);
        }
    }
}