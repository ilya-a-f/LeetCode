public class Solution
{
    public int ShoppingOffers(
        IList<int> price, IList<IList<int>> special, IList<int> needs)
    {
        var n = price.Count;
        return Search(index: 0);

        int Search(int index)
        {
            if (index == special.Count)
            {
                var payment = 0;

                for (var i = 0; i < n; i++)
                    payment += needs[i] * price[i];

                return payment;
            }

            var result = Search(index + 1);

            if (IsValid(special[index], needs))
            {
                ApplySpecial(special[index], needs);
                var payment = Search(index) + special[index][n];
                result = Math.Min(result, payment);
                CancelSpecial(special[index], needs);
            }

            return result;
        }

        void ApplySpecial(IList<int> special, IList<int> needs)
        {
            for (var j = 0; j < n; j++)
                needs[j] -= special[j];
        }

        void CancelSpecial(IList<int> special, IList<int> needs)
        {
            for (var j = 0; j < n; j++)
                needs[j] += special[j];
        }

        bool IsValid(IList<int> special, IList<int> needs)
        {
            for (var j = 0; j < n; j++)
            {
                if (needs[j] < special[j])
                    return false;
            }

            return true;
        }
    }
}