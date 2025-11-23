namespace lab3
{
    public class ItemRepository
    {
        private List<Item> _items = new List<Item>();

        public List<Item> GetAll() => _items;

        public void SetItems(List<Item> items) => _items = items;

        public void AddItem(Item item) => _items.Add(item);

        public void RemoveItem(Item item) => _items.Remove(item);

        public List<Item> Search(string nameFilter, string surnameFilter, int minRating)
        {
            var query = _items.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nameFilter))
                query = query.Where(x => x.Name.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(surnameFilter))
                query = query.Where(x => x.Surname.Contains(surnameFilter, StringComparison.OrdinalIgnoreCase));


            if (minRating > 0)
            {
                query = query.Where(x => x.Rating == minRating);
            }

            return query.ToList();
        }
    }
}