
namespace MapMP4ShowFilesIntoFolders
{
    partial class frmMainMapShowsToFiles
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainMapShowsToFiles));
            this.lblSelectFolderOfShowFiles = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblSelectShowFolder = new System.Windows.Forms.Label();
            this.btnPreviewMapping = new System.Windows.Forms.Button();
            this.pnlBottomButtons = new System.Windows.Forms.Panel();
            this.btnMoveFiles = new System.Windows.Forms.Button();
            this.lvwMapping = new System.Windows.Forms.ListView();
            this.colSelectFileToMap = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEpisodePlaceHolder = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEpisodeToUse = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.fsSelectUseFilesFolder = new TVShowSeasonFileStructureSetup.ucFileSelector();
            this.fsSelectShowFilesFolder = new TVShowSeasonFileStructureSetup.ucFileSelector();
            this.picInFormAppLogo = new System.Windows.Forms.PictureBox();
            this.lblVersion = new System.Windows.Forms.Label();
            this.pnlBottomButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picInFormAppLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSelectFolderOfShowFiles
            // 
            this.lblSelectFolderOfShowFiles.AutoSize = true;
            this.lblSelectFolderOfShowFiles.Location = new System.Drawing.Point(115, 21);
            this.lblSelectFolderOfShowFiles.Name = "lblSelectFolderOfShowFiles";
            this.lblSelectFolderOfShowFiles.Size = new System.Drawing.Size(666, 24);
            this.lblSelectFolderOfShowFiles.TabIndex = 1;
            this.lblSelectFolderOfShowFiles.Text = "Select Folder Containing  Show Files (Location of Placeholder.txt files)";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(827, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(161, 37);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // lblSelectShowFolder
            // 
            this.lblSelectShowFolder.AutoSize = true;
            this.lblSelectShowFolder.Location = new System.Drawing.Point(115, 106);
            this.lblSelectShowFolder.Name = "lblSelectShowFolder";
            this.lblSelectShowFolder.Size = new System.Drawing.Size(472, 24);
            this.lblSelectShowFolder.TabIndex = 4;
            this.lblSelectShowFolder.Text = "Select Show Folder (Location of Video.mp4 Files)";
            // 
            // btnPreviewMapping
            // 
            this.btnPreviewMapping.Enabled = false;
            this.btnPreviewMapping.Location = new System.Drawing.Point(155, -1);
            this.btnPreviewMapping.Name = "btnPreviewMapping";
            this.btnPreviewMapping.Size = new System.Drawing.Size(216, 37);
            this.btnPreviewMapping.TabIndex = 5;
            this.btnPreviewMapping.Text = "Preview Mapping";
            this.btnPreviewMapping.UseVisualStyleBackColor = true;
            // 
            // pnlBottomButtons
            // 
            this.pnlBottomButtons.Controls.Add(this.lblVersion);
            this.pnlBottomButtons.Controls.Add(this.btnMoveFiles);
            this.pnlBottomButtons.Controls.Add(this.btnClose);
            this.pnlBottomButtons.Controls.Add(this.btnPreviewMapping);
            this.pnlBottomButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomButtons.Location = new System.Drawing.Point(0, 572);
            this.pnlBottomButtons.Name = "pnlBottomButtons";
            this.pnlBottomButtons.Size = new System.Drawing.Size(1024, 37);
            this.pnlBottomButtons.TabIndex = 6;
            // 
            // btnMoveFiles
            // 
            this.btnMoveFiles.Enabled = false;
            this.btnMoveFiles.Location = new System.Drawing.Point(390, 0);
            this.btnMoveFiles.Name = "btnMoveFiles";
            this.btnMoveFiles.Size = new System.Drawing.Size(413, 34);
            this.btnMoveFiles.TabIndex = 7;
            this.btnMoveFiles.Text = "Replace Placeholder with Real File";
            this.btnMoveFiles.UseVisualStyleBackColor = true;
            // 
            // lvwMapping
            // 
            this.lvwMapping.CheckBoxes = true;
            this.lvwMapping.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSelectFileToMap,
            this.colStatus,
            this.colEpisodePlaceHolder,
            this.colEpisodeToUse});
            this.lvwMapping.GridLines = true;
            this.lvwMapping.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvwMapping.HideSelection = false;
            this.lvwMapping.Location = new System.Drawing.Point(41, 201);
            this.lvwMapping.Name = "lvwMapping";
            this.lvwMapping.ShowGroups = false;
            this.lvwMapping.Size = new System.Drawing.Size(947, 349);
            this.lvwMapping.TabIndex = 7;
            this.lvwMapping.UseCompatibleStateImageBehavior = false;
            this.lvwMapping.View = System.Windows.Forms.View.Details;
            // 
            // colSelectFileToMap
            // 
            this.colSelectFileToMap.Text = "Select File ToMap";
            this.colSelectFileToMap.Width = 185;
            // 
            // colStatus
            // 
            this.colStatus.Text = "Status";
            this.colStatus.Width = 74;
            // 
            // colEpisodePlaceHolder
            // 
            this.colEpisodePlaceHolder.Text = "Episode Place Holder";
            this.colEpisodePlaceHolder.Width = 412;
            // 
            // colEpisodeToUse
            // 
            this.colEpisodeToUse.Text = "Episode To Use";
            this.colEpisodeToUse.Width = 211;
            // 
            // fsSelectUseFilesFolder
            // 
            this.fsSelectUseFilesFolder.FileName = "";
            this.fsSelectUseFilesFolder.FileType = "";
            this.fsSelectUseFilesFolder.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fsSelectUseFilesFolder.Location = new System.Drawing.Point(115, 136);
            this.fsSelectUseFilesFolder.Margin = new System.Windows.Forms.Padding(6);
            this.fsSelectUseFilesFolder.Name = "fsSelectUseFilesFolder";
            this.fsSelectUseFilesFolder.SelectFolder = true;
            this.fsSelectUseFilesFolder.Size = new System.Drawing.Size(652, 42);
            this.fsSelectUseFilesFolder.TabIndex = 3;
            // 
            // fsSelectShowFilesFolder
            // 
            this.fsSelectShowFilesFolder.FileName = "";
            this.fsSelectShowFilesFolder.FileType = "";
            this.fsSelectShowFilesFolder.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fsSelectShowFilesFolder.Location = new System.Drawing.Point(115, 51);
            this.fsSelectShowFilesFolder.Margin = new System.Windows.Forms.Padding(6);
            this.fsSelectShowFilesFolder.Name = "fsSelectShowFilesFolder";
            this.fsSelectShowFilesFolder.SelectFolder = true;
            this.fsSelectShowFilesFolder.Size = new System.Drawing.Size(652, 42);
            this.fsSelectShowFilesFolder.TabIndex = 0;
            // 
            // picInFormAppLogo
            // 
            this.picInFormAppLogo.Image = ((System.Drawing.Image)(resources.GetObject("picInFormAppLogo.Image")));
            this.picInFormAppLogo.Location = new System.Drawing.Point(12, 12);
            this.picInFormAppLogo.Name = "picInFormAppLogo";
            this.picInFormAppLogo.Size = new System.Drawing.Size(71, 69);
            this.picInFormAppLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picInFormAppLogo.TabIndex = 12;
            this.picInFormAppLogo.TabStop = false;
            this.picInFormAppLogo.Click += new System.EventHandler(this.picInFormAppLogo_Click);
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersion.Location = new System.Drawing.Point(9, 19);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(49, 15);
            this.lblVersion.TabIndex = 14;
            this.lblVersion.Text = "version";
            this.lblVersion.Click += new System.EventHandler(this.lblVersion_Click);
            // 
            // frmMainMapShowsToFiles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 609);
            this.Controls.Add(this.picInFormAppLogo);
            this.Controls.Add(this.lvwMapping);
            this.Controls.Add(this.pnlBottomButtons);
            this.Controls.Add(this.lblSelectShowFolder);
            this.Controls.Add(this.fsSelectUseFilesFolder);
            this.Controls.Add(this.lblSelectFolderOfShowFiles);
            this.Controls.Add(this.fsSelectShowFilesFolder);
            this.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmMainMapShowsToFiles";
            this.Text = "Main Map Shows To Files";
            this.Load += new System.EventHandler(this.frmMainMapShowsToFiles_Load);
            this.pnlBottomButtons.ResumeLayout(false);
            this.pnlBottomButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picInFormAppLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TVShowSeasonFileStructureSetup.ucFileSelector fsSelectShowFilesFolder;
        private System.Windows.Forms.Label lblSelectFolderOfShowFiles;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblSelectShowFolder;
        private TVShowSeasonFileStructureSetup.ucFileSelector fsSelectUseFilesFolder;
        private System.Windows.Forms.Button btnPreviewMapping;
        private System.Windows.Forms.Panel pnlBottomButtons;
        private System.Windows.Forms.Button btnMoveFiles;
        private System.Windows.Forms.ListView lvwMapping;
        private System.Windows.Forms.ColumnHeader colSelectFileToMap;
        private System.Windows.Forms.ColumnHeader colEpisodePlaceHolder;
        private System.Windows.Forms.ColumnHeader colEpisodeToUse;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.PictureBox picInFormAppLogo;
        private System.Windows.Forms.Label lblVersion;
    }
}

