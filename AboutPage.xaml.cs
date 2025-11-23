namespace lab3
{
    public partial class AboutPage : ContentPage
    {
        public AboutPage()
        {
            InitializeComponent();
        }

        private async void BtnOk_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}