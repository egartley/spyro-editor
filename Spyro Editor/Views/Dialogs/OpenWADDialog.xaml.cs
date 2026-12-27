using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using Spyro_Editor.Constants;
using Spyro_Editor.Binary;
using System;
using System.IO;

namespace Spyro_Editor.Views.Dialogs
{
    public sealed partial class OpenWADDialog : ContentDialog
    {
        public string? Path;
        public Game SelectedGame => (Game)GameComboBox.SelectedIndex;
        private string[] Games = GameNames.All;
        private WindowId WindowId;

        public OpenWADDialog(WindowId windowId)
        {
            InitializeComponent();
            WindowId = windowId;
            BrowseButton.Focus(FocusState.Keyboard);
        }

        private async void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            FileOpenPicker opener = new FileOpenPicker(WindowId)
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                FileTypeFilter = { ".wad" }
            };
            var result = await opener.PickSingleFileAsync();
            if (result is not null)
            {
                Path = result.Path;
                PathTextBox.Text = Path;
                AutoSelectGame();
                UpdateOpenButton();
            }
        }

        private void AutoSelectGame()
        {
            try
            {
                using (var wadFile = File.Open(Path!, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (var reader = new BinaryReader(wadFile))
                    {
                        Game? detectedGame = null;
                        int sfCount = WAD.GetSubfileCount(reader);
                        foreach (var (game, count) in GameSignatures.SubfileCounts)
                        {
                            if (sfCount == count)
                            {
                                detectedGame = game;
                                break;
                            }
                        }
                        if (detectedGame is not null)
                        {
                            GameComboBox.SelectedIndex = (int)detectedGame;
                        }
                    }
                }
            }
            catch (IOException)
            {
                // leave selection as is
            }
        }

        private void GameComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateOpenButton();
        }

        private void UpdateOpenButton()
        {
            IsPrimaryButtonEnabled = Path is not null && GameComboBox.SelectedIndex >= 0;
        }
    }
}
