public class Solution
{
    public int ShoppingOffers(
        IList<int> price, IList<IList<int>> special, IList<int> needs)
    {
        var cache = new Dictionary<string, int>();
        var n = price.Count;
        return Search();

        int Search()
        {
            var key = string.Concat(needs);

            if (cache.TryGetValue(key, out var result))
                return result;

            result = GetDirectPayment(needs);

            foreach (var spec in special)
            {
                if (!IsValid(spec, needs))
                    continue;
                
                ApplySpecial(spec, needs);
                var payment = Search() + spec[n];
                result = Math.Min(result, payment);
                CancelSpecial(spec, needs);
            }

            return cache[key] = result;
        }

        int GetDirectPayment(IList<int> needs)
        {
            var payment = 0;

            for (var i = 0; i < n; i++)
                payment += needs[i] * price[i];

            return payment;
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