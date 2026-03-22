using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Windows.Forms;

namespace MapMP4ShowFilesIntoFolders
{
    public partial class frmMainMapShowsToFiles : Form
    {
        private readonly List<FileMapItem> _mapItems = new List<FileMapItem>();
 
        public frmMainMapShowsToFiles()
        {
            InitializeComponent();
            WireUpEvents();
            SetupForm();
        }

        private void WireUpEvents()
        {
            this.Load += frmMainMapShowsToFiles_Load;
            btnClose.Click += BtnClose_Click;
            btnPreviewMapping.Click += BtnPreviewMapping_Click;
            btnMoveFiles.Click += BtnMoveFiles_Click;
            lvwMapping.ItemChecked += LvwMapping_ItemChecked;
            fsSelectShowFilesFolder.FileNameChanged += FileSelector_FileNameChanged;
            fsSelectUseFilesFolder.FileNameChanged += FileSelector_FileNameChanged;
        }

        private void SetupForm()
        {
            fsSelectShowFilesFolder.SelectFolder = true;
            fsSelectUseFilesFolder.SelectFolder = true;

            lvwMapping.FullRowSelect = true;
            lvwMapping.MultiSelect = false;
            lvwMapping.HideSelection = false;
            lvwMapping.GridLines = true;
            lvwMapping.CheckBoxes = true;

            SetButtonStates();
        }

        private void frmMainMapShowsToFiles_Load(object sender, EventArgs e)
        {
            this.lblVersion.Text = String.Format("Version {0}", AssemblyVersion);

            SetButtonStates();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnPreviewMapping_Click(object sender, EventArgs e)
        {
            try
            {
                lvwMapping.Items.Clear();
                _mapItems.Clear();

                string showFolder = SafeTrim(fsSelectShowFilesFolder.FileName);
                string useFilesFolder = SafeTrim(fsSelectUseFilesFolder.FileName);

                if (!Directory.Exists(showFolder))
                {
                    MessageBox.Show("Show folder does not exist.", "Invalid Show Folder",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Directory.Exists(useFilesFolder))
                {
                    MessageBox.Show("Use files folder does not exist.", "Invalid Source Folder",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string[] validPlaceHolderExtensions =
                {
                 ".txt"
                };

                string[] validSourceHolderExtensions =
 {
                 ".mp4", ".mkv", ".avi", ".mov", ".m4v", ".wmv"
            };

                List<string> placeholderFiles = GetVideoFiles(showFolder, validPlaceHolderExtensions, true);
                List<string> sourceFiles = GetVideoFiles(useFilesFolder, validSourceHolderExtensions, false);
                //List<string> placeholderFiles = GetVideoFiles(showFolder, validPlaceHolderExtensions,false);
                //List<string> sourceFiles = GetVideoFiles(useFilesFolder, validSourceHolderExtensions,false);

                if (placeholderFiles.Count == 0)
                {
                    MessageBox.Show("No placeholder video files were found in the selected show folder.",
                        "No Placeholder Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (sourceFiles.Count == 0)
                {
                    MessageBox.Show("No source video files were found in the selected use files folder.",
                        "No Source Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Dictionary<string, List<string>> sourceLookup = BuildSourceLookup(sourceFiles);

                foreach (string placeholderPath in placeholderFiles.OrderBy(f => f))
                {
                    string placeholderName = Path.GetFileName(placeholderPath);
                    string placeholderRelative = GetRelativePathSafe(showFolder, placeholderPath);
                    string episodeCode = ExtractEpisodeCode(placeholderName);

                    FileMapItem mapItem = new FileMapItem();
                    mapItem.PlaceholderFilePath = placeholderPath;
                    mapItem.PlaceholderFileName = placeholderName;
                    mapItem.PlaceholderRelativePath = placeholderRelative;
                    mapItem.EpisodeCode = episodeCode;
                    mapItem.FinalFileName = placeholderName;

                    if (string.IsNullOrWhiteSpace(episodeCode))
                    {
                        mapItem.StatusText = "✖ BAD NAME";
                        mapItem.StatusType = MapStatusType.Error;
                    }
                    else if (!sourceLookup.ContainsKey(episodeCode))
                    {
                        mapItem.StatusText = "⚠ MISSING";
                        mapItem.StatusType = MapStatusType.Warning;
                    }
                    else if (sourceLookup[episodeCode].Count > 1)
                    {
                        mapItem.StatusText = "✖ DUPLICATE";
                        mapItem.StatusType = MapStatusType.Error;
                        mapItem.SourceFilePath = sourceLookup[episodeCode][0];
                        mapItem.SourceFileName = Path.GetFileName(mapItem.SourceFilePath);
                    }
                    else
                    {
                        mapItem.SourceFilePath = sourceLookup[episodeCode][0];
                        mapItem.SourceFileName = Path.GetFileName(mapItem.SourceFilePath);
                        mapItem.StatusText = "✓ MATCHED";
                        mapItem.StatusType = MapStatusType.Ok;
                    }

                    _mapItems.Add(mapItem);
                    AddMapItemToListView(mapItem);
                }

                SetButtonStates();

                MessageBox.Show(
                    "Preview mapping complete." + Environment.NewLine + Environment.NewLine +
                    "Matched: " + _mapItems.Count(x => x.StatusType == MapStatusType.Ok) + Environment.NewLine +
                    "Warnings: " + _mapItems.Count(x => x.StatusType == MapStatusType.Warning) + Environment.NewLine +
                    "Errors: " + _mapItems.Count(x => x.StatusType == MapStatusType.Error),
                    "Preview Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while previewing mapping:" + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMoveFiles_Click(object sender, EventArgs e)
        {
            try
            {
                List<ListViewItem> checkedItems = lvwMapping.CheckedItems.Cast<ListViewItem>().ToList();

                if (checkedItems.Count == 0)
                {
                    MessageBox.Show("Please check at least one valid row to move.",
                        "Nothing Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                List<ListViewItem> invalidCheckedItems = checkedItems
                    .Where(x =>
                    {
                        FileMapItem item = x.Tag as FileMapItem;
                        return item == null || item.StatusType != MapStatusType.Ok;
                    })
                    .ToList();

                if (invalidCheckedItems.Count > 0)
                {
                    MessageBox.Show("One or more checked rows are not valid matches. Uncheck warning/error rows first.",
                        "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    "This will delete the placeholder file and replace it with the matched real file for all checked rows." +
                    Environment.NewLine + Environment.NewLine +
                    "Continue?",
                    "Confirm Replace",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr != DialogResult.Yes)
                {
                    return;
                }

                int iSuccess = 0;
                int iFail = 0;
                List<string> lstErrors = new List<string>();

                foreach (ListViewItem lvi in checkedItems)
                {
                    FileMapItem item = lvi.Tag as FileMapItem;
                    if (item == null)
                    {
                        iFail++;
                        lstErrors.Add("A checked row had no mapping data.");
                        continue;
                    }

                    try
                    {
                        if (!File.Exists(item.PlaceholderFilePath))
                            throw new Exception("Placeholder file not found: " + item.PlaceholderFilePath);

                        if (!File.Exists(item.SourceFilePath))
                            throw new Exception("Source file not found: " + item.SourceFilePath);

                        string targetFolder = Path.GetDirectoryName(item.PlaceholderFilePath);
                        //string targetPath = Path.Combine(targetFolder, item.FinalFileName);
                        string sourceExtension = Path.GetExtension(item.SourceFilePath);
                        string targetFileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.PlaceholderFileName);
                        string targetPath = Path.Combine(targetFolder, targetFileNameWithoutExtension + sourceExtension);

                        File.Delete(item.PlaceholderFilePath);

                        if (File.Exists(targetPath))
                            throw new Exception("Target file already exists: " + targetPath);

                        File.Move(item.SourceFilePath, targetPath);

                        iSuccess++;
                    }
                    catch (Exception rowEx)
                    {
                        iFail++;
                        lstErrors.Add(item.PlaceholderFileName + " : " + rowEx.Message);
                    }
                }

                string sMessage =
                    "Completed." + Environment.NewLine + Environment.NewLine +
                    "Successful: " + iSuccess + Environment.NewLine +
                    "Failed: " + iFail;

                if (lstErrors.Count > 0)
                {
                    sMessage += Environment.NewLine + Environment.NewLine +
                                "Errors:" + Environment.NewLine +
                                string.Join(Environment.NewLine, lstErrors.Take(10));

                    if (lstErrors.Count > 10)
                        sMessage += Environment.NewLine + "...and more";
                }

                MessageBox.Show(sMessage,
                    "Replace Results",
                    MessageBoxButtons.OK,
                    iFail == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

             }
            catch (Exception ex)
            {
                MessageBox.Show("Error while replacing files:" + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LvwMapping_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            SetButtonStates();
        }

        private void FileSelector_FileNameChanged(object sender, EventArgs e)
        {
            SetButtonStates();
        }

        private void SetButtonStates()
        {
            bool bShowFolderOk = Directory.Exists(SafeTrim(fsSelectShowFilesFolder.FileName));
            bool bUseFolderOk = Directory.Exists(SafeTrim(fsSelectUseFilesFolder.FileName));

            btnPreviewMapping.Enabled = bShowFolderOk && bUseFolderOk;
            btnMoveFiles.Enabled = HasCheckedValidRows();
        }

        private bool HasCheckedValidRows()
        {
            if (lvwMapping.Items.Count == 0)
                return false;

            foreach (ListViewItem lvi in lvwMapping.CheckedItems)
            {
                FileMapItem item = lvi.Tag as FileMapItem;
                if (item != null && item.StatusType == MapStatusType.Ok)
                    return true;
            }

            return false;
        }

        private void AddMapItemToListView(FileMapItem mapItem)
        {
            ListViewItem lvi = new ListViewItem(mapItem.SourceFileName ?? "");
            lvi.Tag = mapItem;
            lvi.Checked = mapItem.StatusType == MapStatusType.Ok;

            lvi.SubItems.Add(mapItem.StatusText);
            lvi.SubItems.Add(mapItem.PlaceholderRelativePath);
            lvi.SubItems.Add(mapItem.FinalFileName);

            ApplyRowStyle(lvi, mapItem.StatusType);

            lvwMapping.Items.Add(lvi);
        }

        private void ApplyRowStyle(ListViewItem item, MapStatusType statusType)
        {
            item.UseItemStyleForSubItems = true;

            switch (statusType)
            {
                case MapStatusType.Ok:
                    item.BackColor = Color.LightGreen;
                    item.ForeColor = Color.Black;
                    break;

                case MapStatusType.Warning:
                    item.BackColor = Color.LightYellow;
                    item.ForeColor = Color.Black;
                    break;

                case MapStatusType.Error:
                    item.BackColor = Color.LightPink;
                    item.ForeColor = Color.Black;
                    break;

                default:
                    item.BackColor = Color.White;
                    item.ForeColor = Color.Black;
                    break;
            }
        }

        private List<string> GetVideoFiles(string folderPath, string[] filterTouse, bool includeSubFolders)
        {
            SearchOption searchOption = includeSubFolders
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;

            //string[] validExtensions = 
            //{
            //     ".mp4", ".mkv", ".avi", ".mov", ".m4v", ".wmv"
            //};

            return Directory.GetFiles(folderPath, "*.*", searchOption)
                //.Where(f => validExtensions.Contains(Path.GetExtension(f).ToLower()))
                .Where(f => filterTouse.Contains(Path.GetExtension(f).ToLower()))
                .OrderBy(f => f)
                .ToList();
        }

        private Dictionary<string, List<string>> BuildSourceLookup(List<string> sourceFiles)
        {
            Dictionary<string, List<string>> dict = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (string filePath in sourceFiles)
            {
                string fileName = Path.GetFileName(filePath);
                string episodeCode = ExtractEpisodeCode(fileName);

                if (string.IsNullOrWhiteSpace(episodeCode))
                    continue;

                if (!dict.ContainsKey(episodeCode))
                    dict.Add(episodeCode, new List<string>());

                dict[episodeCode].Add(filePath);
            }

            return dict;
        }

        private string ExtractEpisodeCode(string fileName)
        {
            Match match = Regex.Match(fileName, @"S\d{2}E\d{2}", RegexOptions.IgnoreCase);

            if (match.Success)
                return match.Value.ToUpper();

            return "";
        }

        private string SafeTrim(string value)
        {
            return (value ?? "").Trim();
        }

        private string GetRelativePathSafe(string rootFolder, string fullPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rootFolder))
                    return fullPath;

                if (!rootFolder.EndsWith(Path.DirectorySeparatorChar.ToString()))
                    rootFolder += Path.DirectorySeparatorChar;

                Uri rootUri = new Uri(rootFolder);
                Uri fileUri = new Uri(fullPath);
                string relativePath = Uri.UnescapeDataString(rootUri.MakeRelativeUri(fileUri).ToString());

                return relativePath.Replace("/", "\\");
            }
            catch
            {
                return fullPath;
            }
        }

        private void picInFormAppLogo_Click(object sender, EventArgs e)
        {
            using (var about = new frmAbout())
            {
                about.ShowDialog();
            }
        }

        private void lblVersion_Click(object sender, EventArgs e)
        {
            using (var about = new frmAbout())
            {
                about.ShowDialog();
            }
        }

        #region Assembly Attribute Accessors

        public string AssemblyTitle
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0)
                {
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != "")
                    {
                        return titleAttribute.Title;
                    }
                }
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
            }
        }

        public string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public string AssemblyDescription
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }
        #endregion
    }

    public class FileMapItem
    {
        public string EpisodeCode { get; set; }

        public string PlaceholderFilePath { get; set; }
        public string PlaceholderFileName { get; set; }
        public string PlaceholderRelativePath { get; set; }

        public string SourceFilePath { get; set; }
        public string SourceFileName { get; set; }

        public string FinalFileName { get; set; }

        public string StatusText { get; set; }
        public MapStatusType StatusType { get; set; }
    }

    public enum MapStatusType
    {
        None = 0,
        Ok = 1,
        Warning = 2,
        Error = 3
    }
}