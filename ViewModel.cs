using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace _12._03
{
    internal class ViewModel : ViewModelBase
    {
        private string _text;
        public string Text
        {
            get { return _text; }
            set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged(nameof(Text));
                    OnPropertyChanged(nameof(TextLength));
                }
            }
        }
        private bool _isBold;
        public bool IsBold { get { return _isBold; } set { _isBold = value; OnPropertyChanged(nameof(IsBold)); OnPropertyChanged(nameof(FontWeight)); } }
        public FontWeight FontWeight { get { return _isBold ? FontWeights.Bold : FontWeights.Normal; } }

        private bool _isUpperCase;
        public bool IsUpperCase
        {
            get { return _isUpperCase; }
            set { _isUpperCase = value; OnPropertyChanged(nameof(IsUpperCase)); OnPropertyChanged(nameof(DisplayText)); }
        }

        public string DisplayText
        {
            get
            { return IsUpperCase ? _text.ToUpper() : _text; }
        }

        private bool _isItalic;
        public bool IsItalic
        {
            get { return _isItalic; }
            set { _isItalic = value; OnPropertyChanged(nameof(IsItalic)); OnPropertyChanged(nameof(FontStyle)); }
        }
        public FontStyle FontStyle { get { return _isItalic ? FontStyles.Italic : FontStyles.Normal; } }

        private bool _isUnderlined = false;
        public bool IsUnderlined
        {
            get { return _isUnderlined; }
            set { _isUnderlined = value; OnPropertyChanged(nameof(IsUnderlined)); OnPropertyChanged(nameof(TextDecoration)); }
        }

        public TextDecorationCollection TextDecoration { get { return _isUnderlined ? TextDecorations.Underline : null; } }

        private string _backgroundColor = "White";
        public string BackgroundColor
        {
            get { return _backgroundColor; }
            set { _backgroundColor = value; OnPropertyChanged(nameof(BackgroundColor)); }
        }

        private string _foregroundColor = "Black";
        public string ForegroundColor
        {
            get { return _foregroundColor; }
            set { _foregroundColor = value; OnPropertyChanged(nameof(ForegroundColor)); }
        }

        private int _fontSize = 12;
        public int FontSize
        {
            get { return _fontSize; }
            set { _fontSize = value; OnPropertyChanged(nameof(FontSize)); }
        }

        public int TextLength
        {
            get { return _text?.Length == null ? 0 : _text.Length; }
        }
    }
}
