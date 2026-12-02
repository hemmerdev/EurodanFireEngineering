using Eurodan.Core.Models;

// This represents one building choice in the project creation form. 

namespace Eurodan.WPF.ViewModels
{
    public class BuildingSelectionViewModel(Building building) : ViewModelBase
    {
        private bool _isSelected;

        public Building Building { get; } = building ?? throw new ArgumentNullException(nameof(building));

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
