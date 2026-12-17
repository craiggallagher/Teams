
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Teams.Desktop.Services;

namespace Teams.Desktop.ViewModels
{
    public partial class TeamsViewModel : ObservableObject
    {   
        private readonly ImagePickerService _imagePickerService= new();

        [ObservableProperty]
        private string? _selectedImagePath;

        [ObservableProperty]
        private byte[]? _selectedImageData;

        [ObservableProperty]
        private string _pageTitle = "Premier League Teams";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RemoveTeamCommand))]
        private string? _selectedTeam;

        [ObservableProperty]
        private ObservableCollection<string> _teams = new()
        {
            "Arsenal",
            "Liverpool",
            "Manchester United"
        };

        public bool CanRemoveTeam() => SelectedTeam is not null;

        [RelayCommand]
        public void ChangeTitle()
        {
            PageTitle = "My Football Team";
        }
        [RelayCommand]
        public void AddTeam()
        {
            Teams.Add("Chelsea");
        }

        [RelayCommand(CanExecute = nameof(CanRemoveTeam))]
        public void RemoveTeam()
        {
            if (SelectedTeam is not null)
            {
                Teams.Remove(SelectedTeam);
                SelectedTeam = null;
            }
        }

        [RelayCommand]
        private void SelectImage()
        {
            SelectedImagePath = _imagePickerService.PickImage();

            if (SelectedImagePath is not null)
            {
                SelectedImageData = _imagePickerService.ReadImage(SelectedImagePath);
            }

            else
            {
                SelectedImageData = null;
            }


        }


    }
}
