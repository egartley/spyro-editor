using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Spyro_Editor.Models
{
    public partial class PartListModel : ObservableModel
    {
        public const string SelectionEffect = "selection";
        public ObservableCollection<PartListItem> Items = new();
        public event Action<IReadOnlyList<PartListItem>>? VisibilityChanged;
        private bool IsUpdatingAll;
        public string? Title
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }

        public void Load(int count)
        {
            Items.Clear();
            for (int i = 0; i < count; i++)
            {
                PartListItem item = new PartListItem() { Id = i, IsVisible = true };
                item.PropertyChanged += PartListItem_PropertyChanged;
                Items.Add(item);
            }
            Title = $"Parts ({count})";
        }

        public void SetAllVisible(bool isVisible)
        {
            List<PartListItem> changed = [];
            IsUpdatingAll = true;
            foreach (PartListItem item in Items)
            {
                if (item.IsVisible != isVisible)
                {
                    item.IsVisible = isVisible;
                    changed.Add(item);
                }
            }
            IsUpdatingAll = false;
            if (changed.Count > 0)
            {
                VisibilityChanged?.Invoke(changed);
            }
        }

        public void Clear()
        {
            Items.Clear();
        }

        private void PartListItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (!IsUpdatingAll && sender is PartListItem item && e.PropertyName == nameof(PartListItem.IsVisible))
            {
                VisibilityChanged?.Invoke([item]);
            }
        }
    }

    public class PartListItem : ObservableModel
    {
        public int Id;
        public bool IsVisible
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
