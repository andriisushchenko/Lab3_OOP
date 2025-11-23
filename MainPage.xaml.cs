namespace lab3
{
    public partial class MainPage : ContentPage
    {
        private string _mainFilePath = Path.Combine(FileSystem.AppDataDirectory, "data.json");

        private ItemRepository _repository;
        private FileManager _fileManager;

        public MainPage()
        {
            InitializeComponent();

            _repository = new ItemRepository();
            _fileManager = new FileManager();

            UpdateGrid();
        }

        private async void BtnLoad_Clicked(object sender, EventArgs e)
        {
            try
            {
                var customFileType = new FilePickerFileType(
                        new Dictionary<DevicePlatform, IEnumerable<string>>
                        {
                            { DevicePlatform.WinUI, new[] { ".json" } }
                        });

                var options = new PickOptions
                {
                    PickerTitle = "load JSON file",
                    FileTypes = customFileType,
                };

                var result = await FilePicker.Default.PickAsync(options);

                if (result != null)
                {
                   
                    _mainFilePath = result.FullPath;

                    var items = _fileManager.OpenFile(_mainFilePath);
                    _repository.SetItems(items);
                    UpdateGrid();

                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void BtnSave_Clicked(object sender, EventArgs e)
        {
            try
            {
                var items = _repository.GetAll();
                _fileManager.SaveToFile(_mainFilePath, items);
                await DisplayAlert("Info", "File saved", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private void BtnSearch_Clicked(object sender, EventArgs e)
        {
            string name = SearchName.Text;
            string surname = SearchSurname.Text;
            int.TryParse(SearchRating.Text, out int minRating);

            var results = _repository.Search(name, surname, minRating);
            ItemsCollectionView.ItemsSource = null;
            ItemsCollectionView.ItemsSource = results;
        }

        private void BtnReset_Clicked(object sender, EventArgs e)
        {
            SearchName.Text = string.Empty;
            SearchSurname.Text = string.Empty;
            SearchRating.Text = string.Empty;
            UpdateGrid();
        }

        private async void BtnAdd_Clicked(object sender, EventArgs e)
        {
            var editPage = new EditItemPage(null);
            editPage.OnItemSaved += (s, newItem) =>
            {
                _repository.AddItem(newItem);
                UpdateGrid();
            };
            await Navigation.PushModalAsync(editPage);
        }

        private async void BtnEdit_Clicked(object sender, EventArgs e)
        {
            var selectedItem = ItemsCollectionView.SelectedItem as Item;
            if (selectedItem == null)
            {
                await DisplayAlert("Attention", "Select an item to edit", "OK");
                return;
            }

            var editPage = new EditItemPage(selectedItem);
            editPage.OnItemSaved += (s, updatedItem) =>
            {
                UpdateGrid();
            };
            await Navigation.PushModalAsync(editPage);
        }

        private async void BtnRemove_Clicked(object sender, EventArgs e)
        {
            var selectedItem = ItemsCollectionView.SelectedItem as Item;
            if (selectedItem == null) return;

            bool answer = await DisplayAlert("Confirmation", "Delete item?", "Yes", "No");
            if (answer)
            {
                _repository.RemoveItem(selectedItem);
                UpdateGrid();
            }
        }

        private async void BtnAbout_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new AboutPage());
        }

        public void UpdateGrid()
        {
            ItemsCollectionView.ItemsSource = null;
            ItemsCollectionView.ItemsSource = _repository.GetAll();
        }
    }
}