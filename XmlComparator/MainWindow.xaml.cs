using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using XmlComparator.Models;
using XmlComparator.Views;

namespace XmlComparator
{
    public partial class MainWindow : Window, ICompareView
    {
        public MainWindow()
        {
            InitializeComponent();
            LinkEvents();
        }

        private void LinkEvents()
        {
            SelectFile1Button.Click += (s, e) => SelectFile1Clicked?.Invoke(this, EventArgs.Empty);
            SelectFile2Button.Click += (s, e) => SelectFile2Clicked?.Invoke(this, EventArgs.Empty);
            CompareButton.Click += (s, e) => CompareClicked?.Invoke(this, EventArgs.Empty);
            MergeButton.Click += (s, e) => MergeClicked?.Invoke(this, EventArgs.Empty);
        }

        // --- ICompareView Implementation ---

        public string FilePath1 => File1PathTextBox.Text;
        public string FilePath2 => File2PathTextBox.Text;

        public List<SettingItem> CompareResults
        {
            set => ResultsDataGrid.ItemsSource = value;
        }

        public List<SettingItem> FinalSettings
        {
            get => (List<SettingItem>)ResultsDataGrid.ItemsSource;
        }

        public event EventHandler CompareClicked;
        public event EventHandler MergeClicked;
        public event EventHandler SelectFile1Clicked;
        public event EventHandler SelectFile2Clicked;

        public void ShowSaveDialog(string defaultFileName, string initialDirectory, Action<string> onFileSelected)
        {
            var dialog = new SaveFileDialog
            {
                FileName = defaultFileName,
                InitialDirectory = initialDirectory,
                Filter = "XML Files (*.xml)|*.xml|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                onFileSelected(dialog.FileName);
            }
        }

        public void UpdateFilePath1(string path)
        {
            File1PathTextBox.Text = path;
        }

        public void UpdateFilePath2(string path)
        {
            File2PathTextBox.Text = path;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(this, message);
        }
    }
}
