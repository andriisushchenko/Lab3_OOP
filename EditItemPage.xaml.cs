namespace lab3
{
    public partial class EditItemPage : ContentPage
    {
        private Item _itemToEdit;
        public event EventHandler<Item> OnItemSaved;

        public EditItemPage(Item item = null)
        {
            InitializeComponent();

            if (item != null)
            {
                _itemToEdit = item;
                EntryName.Text = item.Name;
                EntrySurname.Text = item.Surname;
                EntryRating.Text = item.Rating.ToString();
            }
            else
            {
                _itemToEdit = new Item();
            }
        }

        private async void BtnSave_Clicked(object sender, EventArgs e)
        {
            _itemToEdit.Name = EntryName.Text;
            _itemToEdit.Surname = EntrySurname.Text;
            int.TryParse(EntryRating.Text, out int rating);
            _itemToEdit.Rating = rating;

            if (_itemToEdit.Validate())
            {
                OnItemSaved?.Invoke(this, _itemToEdit);
                await Navigation.PopModalAsync();
            }
            else
            {
                await DisplayAlert("Error", "Incorrect data", "OK");
            }
        }

        private async void BtnCancel_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}