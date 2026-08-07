public class Solution
{
    public int ShoppingOffers(
        IList<int> price, IList<IList<int>> special, IList<int> needs)
    {
        var n = price.Count;
        var cache = new Dictionary<(int, string), int>();
        return Search(index: 0);

        int Search(int index)
        {
            var key = (index, string.Concat(needs));
            if (cache.TryGetValue(key, out var result))
                return result;

            if (index == special.Count)
            {
                var payment = 0;

                for (var i = 0; i < n; i++)
                    payment += needs[i] * price[i];

                return cache[key] = payment;
            }

            result = Search(index + 1);

            if (IsValid(special[index], needs))
            {
                ApplySpecial(special[index], needs);
                var payment = Search(index) + special[index][n];
                result = Math.Min(result, payment);
                CancelSpecial(special[index], needs);
            }

            return cache[key] = result;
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