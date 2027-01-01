using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Spyro_Editor.Models;
using System;
using Windows.System;

namespace Spyro_Editor.Views
{
    public sealed partial class PartList : UserControl
    {
        public PartListModel Model = new();
        public event Action<int?>? SelectionChanged;
        public bool IsMenuOpen => PartMenu.IsOpen;

        public PartList()
        {
            InitializeComponent();
        }

        public void Select(int? id)
        {
            if (id is int index)
            {
                PartListItems.Select(index);
                PartListItems.StartBringItemIntoView(index, new BringIntoViewOptions());
            }
            else
            {
                PartListItems.DeselectAll();
            }
        }

        public void ShowMenu(UIElement target, Windows.Foundation.Point position)
        {
            HidePartMenuItem.IsEnabled = PartListItems.SelectedItem is PartListItem { IsVisible: true };
            PartMenu.ShowAt(target, position);
        }

        private void PartListItems_SelectionChanged(ItemsView sender, ItemsViewSelectionChangedEventArgs e)
        {
            SelectionChanged?.Invoke((PartListItems.SelectedItem as PartListItem)?.Id);
        }

        private void PartListItems_PreviewKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key is VirtualKey.Up or VirtualKey.Down or VirtualKey.Left or VirtualKey.Right)
            {
                e.Handled = true;
            }
        }

        private void PartListItem_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            if (sender is ItemContainer { Tag: PartListItem part } container)
            {
                PartListItems.Select(part.Id);
                ShowMenu(container, e.GetPosition(container));
                e.Handled = true;
            }
        }

        private void HidePartMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (PartListItems.SelectedItem is PartListItem part)
            {
                part.IsVisible = false;
            }
        }

        private void ShowAllPartsButton_Click(object sender, RoutedEventArgs e)
        {
            Model.SetAllVisible(true);
        }

        private void HideAllPartsButton_Click(object sender, RoutedEventArgs e)
        {
            Model.SetAllVisible(false);
        }
    }
}
