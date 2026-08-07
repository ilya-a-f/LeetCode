public class Solution
{
    public int ShoppingOffers(
        IList<int> price,
        IList<IList<int>> special,
        IList<int> needs)
    {
        var n = price.Count;
        var cache = new Dictionary<int, int>();
        return GetMinPayment();

        int GetMinPayment()
        {
            var key = GetKey();

            if (cache.TryGetValue(key, out var result))
                return result;

            var minPayment = GetFullPayment();

            foreach (var offer in special)
            {
                if (IsValidSpecial(offer))
                {
                    ApplySpecial(offer);
                    var payment = GetMinPayment() + offer[n];
                    minPayment = Math.Min(payment, minPayment);
                    CancelSpecial(offer);
                }
            }

            return cache[key] = minPayment;
        }

        int GetKey()
        {
            var key = 0;

            foreach (var need in needs)
                key = (key << 4) + need;

            return key;
        }

        int GetFullPayment()
        {
            var fullPayment = 0;

            for (var i = 0; i < n; i++)
                fullPayment += needs[i] * price[i];

            return fullPayment;
        }

        bool IsValidSpecial(IList<int> offer)
        {
            for (var j = 0; j < n; j++)
            {
                if (needs[j] < offer[j])
                    return false;
            }

            return true;
        }

        void ApplySpecial(IList<int> offer)
        {
            for (var j = 0; j < n; j++)
                needs[j] -= offer[j];
        }

        void CancelSpecial(IList<int> offer)
        {
            for (var j = 0; j < n; j++)
                needs[j] += offer[j];
        }
    }
}