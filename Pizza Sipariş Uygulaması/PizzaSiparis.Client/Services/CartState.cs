using PizzaSiparis.Client.Models;

namespace PizzaSiparis.Client.Services
{
    public class CartState
    {
        public List<CartItem> Items { get; private set; } = new();

        public void AddToCart(
            Pizza pizza,
            PizzaSize size,
            decimal unitPrice,
            List<string> removedIngredients,
            List<string> addedExtras)
        {
            // Karsilastirma icin liste siralarini sabitleyelim
            var removedNorm = removedIngredients.OrderBy(x => x).ToList();
            var extrasNorm = addedExtras.OrderBy(x => x).ToList();

            // Ayni konfigurasyon tekrar eklenirse (pizza + boyut + ekstra/cikarilan)
            // sepeti sisirmeyelim, miktari artiralim.
            var existing = Items.FirstOrDefault(x =>
                x.Pizza.Id == pizza.Id &&
                x.Size.Id == size.Id &&
                x.RemovedIngredients.OrderBy(a => a).SequenceEqual(removedNorm) &&
                x.AddedExtras.OrderBy(a => a).SequenceEqual(extrasNorm));

            if (existing is not null)
            {
                existing.Quantity += 1;
                return;
            }

            Items.Add(new CartItem
            {
                Pizza = pizza,
                Size = size,
                UnitPrice = unitPrice,
                Quantity = 1,
                RemovedIngredients = removedNorm,
                AddedExtras = extrasNorm
            });
        }

        public void IncreaseQuantity(Guid cartItemId)
        {
            var item = Items.FirstOrDefault(x => x.Id == cartItemId);
            if (item is null) return;
            item.Quantity += 1;
        }

        public void DecreaseQuantity(Guid cartItemId)
        {
            var item = Items.FirstOrDefault(x => x.Id == cartItemId);
            if (item is null) return;

            item.Quantity -= 1;
            if (item.Quantity <= 0)
                Items.Remove(item);
        }

        public void RemoveItem(Guid cartItemId)
        {
            var item = Items.FirstOrDefault(x => x.Id == cartItemId);
            if (item is null) return;
            Items.Remove(item);
        }

        public decimal GetTotal()
        {
            return Items.Sum(item => item.TotalPrice);
        }

        public void Clear()
        {
            Items.Clear();
        }
    }
}
