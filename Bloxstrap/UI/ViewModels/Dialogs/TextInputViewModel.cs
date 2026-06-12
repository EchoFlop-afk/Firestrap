using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloxstrap.UI.ViewModels.Dialogs
{
    public class TextInputViewModel : ObservableObject
    {
        private string _windowTitle = "";
        public string WindowTitle
        {
            get => _windowTitle;
            set => SetProperty(ref _windowTitle, value);
        }

        private string _promptText = "";
        public string PromptText
        {
            get => _promptText;
            set => SetProperty(ref _promptText, value);
        }

        private string _inputText = "";
        public string InputText
        {
            get => _inputText;
            set
            {
                SetProperty(ref _inputText, value);
                IsInputValid = !string.IsNullOrWhiteSpace(value);
            }
        }

        private bool _isInputValid;
        public bool IsInputValid
        {
            get => _isInputValid;
            set => SetProperty(ref _isInputValid, value);
        }

        public TextInputViewModel(string title, string prompt, string defaultValue)
        {
            WindowTitle = title;
            PromptText = prompt;
            InputText = defaultValue;
            IsInputValid = !string.IsNullOrWhiteSpace(defaultValue);
        }
    }
}