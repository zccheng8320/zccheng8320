using System;
using System.Collections.Generic;
using XmlComparator.Models;

namespace XmlComparator.Views
{
    public interface ICompareView
    {
        // Properties to get file paths from the view
        string FilePath1 { get; }
        string FilePath2 { get; }

        // Property to set the comparison results on the view
        List<SettingItem> CompareResults { set; }

        // Property to get the final, user-edited settings from the view
        List<SettingItem> FinalSettings { get; }

        // Events triggered by user actions
        event EventHandler CompareClicked;
        event EventHandler MergeClicked;
        event EventHandler SelectFile1Clicked;
        event EventHandler SelectFile2Clicked;

        // Methods to interact with the view
        void ShowSaveDialog(string defaultFileName, string initialDirectory, Action<string> onFileSelected);
        void UpdateFilePath1(string path);
        void UpdateFilePath2(string path);
        void ShowMessage(string message);
    }
}
