using System.Collections.ObjectModel;
using System.Diagnostics;
using The49.Maui.BottomSheet;

namespace TodoList
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<string> Categories { get; set; } = new ObservableCollection<string>();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        [Obsolete]
        private async void ToolbarItem_Clicked(object sender, EventArgs e)
        {
            var selection = await DisplayActionSheet("Menu", "Cancel", null, "New Category", "Rename Category", "Delete Category");
            if (selection == "New Category")
            {
                var textCategory = await DisplayPromptAsync("New Category", "Name", "Confirm", "Cancel");
                if (!string.IsNullOrEmpty(textCategory))
                {
                    Categories.Add(textCategory);
                    Debug.WriteLine("Categories: " + Categories.Count);
                };
            };
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            var sheeet = new NewTask();
            sheeet.ShowAsync();
        }
    }
}