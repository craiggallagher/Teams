
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Teams.Desktop.ViewModels
{
    public partial class TeamsViewModel : ObservableObject
    {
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

        
    }
}
