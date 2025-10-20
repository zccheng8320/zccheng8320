using System;
using System.IO;
using Microsoft.Win32;
using XmlComparator.Models;
using XmlComparator.Views;

namespace XmlComparator.Presenters
{
    public class ComparePresenter
    {
        private readonly ICompareView _view;
        private readonly XmlComparer _comparer;
        private readonly XmlMerger _merger;

        public ComparePresenter(ICompareView view)
        {
            _view = view;
            _comparer = new XmlComparer();
            _merger = new XmlMerger();

            // Subscribe to view events
            _view.SelectFile1Clicked += OnSelectFile1Clicked;
            _view.SelectFile2Clicked += OnSelectFile2Clicked;
            _view.CompareClicked += OnCompareClicked;
            _view.MergeClicked += OnMergeClicked;
        }

        private void OnSelectFile1Clicked(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "XML Files (*.xml)|*.xml|All files (*.*)|*.*" };
            if (dialog.ShowDialog() == true)
            {
                _view.UpdateFilePath1(dialog.FileName);
            }
        }

        private void OnSelectFile2Clicked(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "XML Files (*.xml)|*.xml|All files (*.*)|*.*" };
            if (dialog.ShowDialog() == true)
            {
                _view.UpdateFilePath2(dialog.FileName);
            }
        }

        private void OnCompareClicked(object sender, EventArgs e)
        {
            try
            {
                var content1 = File.ReadAllText(_view.FilePath1);
                var content2 = File.ReadAllText(_view.FilePath2);
                var results = _comparer.Compare(content1, content2);
                _view.CompareResults = results;
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Error comparing files: {ex.Message}");
            }
        }

        private void OnMergeClicked(object sender, EventArgs e)
        {
            try
            {
                var finalSettings = _view.FinalSettings;
                if (finalSettings == null || finalSettings.Count == 0)
                {
                    _view.ShowMessage("Nothing to merge.");
                    return;
                }

                var mergedXml = _merger.Merge(finalSettings);

                _view.ShowSaveDialog("Merged.xml", Path.GetDirectoryName(_view.FilePath1), (savePath) =>
                {
                    if (!string.IsNullOrEmpty(savePath))
                    {
                        File.WriteAllText(savePath, mergedXml);
                        _view.ShowMessage($"Successfully saved merged file to:\n{savePath}");
                    }
                });
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Error merging files: {ex.Message}");
            }
        }
    }
}
