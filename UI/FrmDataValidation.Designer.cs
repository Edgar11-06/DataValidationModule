namespace DataValidationModule.UI
{
    partial class FrmDataValidation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ----------------------------------------------------------------
            // Declaración de controles
            // ----------------------------------------------------------------
            this.panelTop          = new System.Windows.Forms.Panel();
            this.lblTitle          = new System.Windows.Forms.Label();
            this.lblSubtitle       = new System.Windows.Forms.Label();
            this.btnImport         = new System.Windows.Forms.Button();
            this.lblFile           = new System.Windows.Forms.Label();

            this.splitMain         = new System.Windows.Forms.SplitContainer();
            this.splitLeft         = new System.Windows.Forms.SplitContainer();

            // Panel de controles (botones + stats)
            this.panelControls     = new System.Windows.Forms.Panel();
            this.grpActions        = new System.Windows.Forms.GroupBox();
            this.btnAnalyze        = new System.Windows.Forms.Button();
            this.btnAutoFix        = new System.Windows.Forms.Button();
            this.btnRemoveDups     = new System.Windows.Forms.Button();
            this.btnApplyChanges   = new System.Windows.Forms.Button();
            this.btnRevert         = new System.Windows.Forms.Button();
            this.btnExportReport   = new System.Windows.Forms.Button();

            this.grpStats          = new System.Windows.Forms.GroupBox();
            this.lblStatRecords    = new System.Windows.Forms.Label();
            this.lblStatColumns    = new System.Windows.Forms.Label();
            this.lblStatErrors     = new System.Windows.Forms.Label();
            this.lblStatDups       = new System.Windows.Forms.Label();
            this.lblStatNulls      = new System.Windows.Forms.Label();
            this.lblStatFixed      = new System.Windows.Forms.Label();
            this.lblStatQuality    = new System.Windows.Forms.Label();
            this.progressBar       = new System.Windows.Forms.ProgressBar();
            this.lblProgress       = new System.Windows.Forms.Label();

            // DataGridView
            this.dataGridView      = new System.Windows.Forms.DataGridView();

            // Panel inferior — reporte de errores
            this.panelReport       = new System.Windows.Forms.Panel();
            this.lblReportTitle    = new System.Windows.Forms.Label();
            this.richTextBoxReport = new System.Windows.Forms.RichTextBox();

            // StatusStrip
            this.statusStrip       = new System.Windows.Forms.StatusStrip();
            this.toolStripStatus   = new System.Windows.Forms.ToolStripStatusLabel();

            // ----------------------------------------------------------------
            // panelTop
            // ----------------------------------------------------------------
            this.panelTop.BackColor   = System.Drawing.Color.FromArgb(44, 62, 80);
            this.panelTop.Dock        = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height      = 70;
            this.panelTop.Padding     = new System.Windows.Forms.Padding(12, 8, 12, 8);

            this.lblTitle.Text      = "🔍  Validación y Corrección de Datasets";
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(14, 8);

            this.lblSubtitle.Text      = "Analice, limpie y exporte datasets con calidad garantizada";
            this.lblSubtitle.Font      = new System.Drawing.Font("Segoe UI", 9f);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(189, 195, 199);
            this.lblSubtitle.AutoSize  = true;
            this.lblSubtitle.Location  = new System.Drawing.Point(16, 36);

            this.btnImport.Text      = "📂  Importar Archivo";
            this.btnImport.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.FlatAppearance.BorderSize = 0;
            this.btnImport.Size      = new System.Drawing.Size(160, 36);
            this.btnImport.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            this.lblFile.Text      = "Ningún archivo cargado";
            this.lblFile.Font      = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Italic);
            this.lblFile.ForeColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.lblFile.AutoSize  = false;
            this.lblFile.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            this.panelTop.Controls.AddRange(new System.Windows.Forms.Control[]
                { this.lblTitle, this.lblSubtitle, this.btnImport, this.lblFile });

            // ----------------------------------------------------------------
            // splitMain (horizontal: izquierda = controles | derecha = grid+reporte)
            // ----------------------------------------------------------------
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Dock           = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Orientation    = System.Windows.Forms.Orientation.Vertical;
            // Ajuste inicial: panel izquierdo 40% / derecho 60%
            // ClientSize.Width es 1280, 40% de 1280 = 512
            this.splitMain.SplitterDistance = 512;
            // Permitir que el panel izquierdo se reduzca un poco si es necesario
            this.splitMain.Panel1MinSize  = 350;

            // ----------------------------------------------------------------
            // Panel izquierdo: botones + estadísticas
            // ----------------------------------------------------------------
            this.panelControls.Dock        = System.Windows.Forms.DockStyle.Fill;
            this.panelControls.BackColor   = System.Drawing.Color.FromArgb(248, 249, 250);
            this.panelControls.Padding     = new System.Windows.Forms.Padding(8);
            this.panelControls.AutoScroll  = true;

            // GroupBox Acciones
            this.grpActions.Text      = "Acciones";
            this.grpActions.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.grpActions.Dock      = System.Windows.Forms.DockStyle.Top;
            // Aumentar altura para mostrar todos los botones sin recorte
            this.grpActions.Height    = 380;
            this.grpActions.AutoSize  = false;
            this.grpActions.Padding   = new System.Windows.Forms.Padding(8);

            void StyleBtn(System.Windows.Forms.Button b, string text, System.Drawing.Color color)
            {
                b.Text      = text;
                b.Font      = new System.Drawing.Font("Segoe UI", 9f);
                b.BackColor = color;
                b.ForeColor = System.Drawing.Color.White;
                b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Dock      = System.Windows.Forms.DockStyle.Top;
                b.Height    = 36;
                b.Margin    = new System.Windows.Forms.Padding(0, 3, 0, 3);
                b.Cursor    = System.Windows.Forms.Cursors.Hand;
                b.Enabled   = false;
            }

            StyleBtn(this.btnAnalyze,      "🔍  Analizar Dataset",          System.Drawing.Color.FromArgb(52, 152, 219));
            StyleBtn(this.btnAutoFix,      "⚙️  Corregir Automáticamente",  System.Drawing.Color.FromArgb(46, 204, 113));
            StyleBtn(this.btnRemoveDups,   "🗑️  Eliminar Duplicados",       System.Drawing.Color.FromArgb(230, 126, 34));
            StyleBtn(this.btnApplyChanges, "✅  Aplicar Cambios",            System.Drawing.Color.FromArgb(39, 174, 96));
            StyleBtn(this.btnRevert,       "↩️  Revertir Cambios",           System.Drawing.Color.FromArgb(127, 140, 141));
            // Botón para guardar dataset modificado
            this.btnSaveFile = new System.Windows.Forms.Button();
            StyleBtn(this.btnSaveFile, "💾  Guardar Archivo", System.Drawing.Color.FromArgb(41, 128, 185));
            StyleBtn(this.btnExportReport, "📄  Exportar Reporte",           System.Drawing.Color.FromArgb(142, 68, 173));

            // Agregar en orden: queremos que Analyze esté arriba y Export/Save abajo
            this.grpActions.Controls.Add(this.btnAnalyze);
            this.grpActions.Controls.Add(this.btnAutoFix);
            this.grpActions.Controls.Add(this.btnRemoveDups);
            this.grpActions.Controls.Add(this.btnApplyChanges);
            this.grpActions.Controls.Add(this.btnRevert);
            this.grpActions.Controls.Add(this.btnSaveFile);
            this.grpActions.Controls.Add(this.btnExportReport);

            // GroupBox Estadísticas
            this.grpStats.Text    = "Estadísticas";
            this.grpStats.Font    = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.grpStats.Dock    = System.Windows.Forms.DockStyle.Top;
            this.grpStats.Height  = 230;
            this.grpStats.Padding = new System.Windows.Forms.Padding(10, 14, 8, 8);

            void StyleStatLabel(System.Windows.Forms.Label l, string text)
            {
                l.Text      = text;
                l.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
                l.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
                l.Dock      = System.Windows.Forms.DockStyle.Top;
                l.Height    = 22;
                l.Padding   = new System.Windows.Forms.Padding(2, 0, 0, 0);
            }

            StyleStatLabel(this.lblStatQuality,  "📊 Calidad:        —");
            StyleStatLabel(this.lblStatFixed,    "✅ Correcciones:  —");
            StyleStatLabel(this.lblStatNulls,    "⬜ Nulos:          —");
            StyleStatLabel(this.lblStatDups,     "♻️ Duplicados:     —");
            StyleStatLabel(this.lblStatErrors,   "❌ Errores:        —");
            StyleStatLabel(this.lblStatColumns,  "📋 Columnas:       —");
            StyleStatLabel(this.lblStatRecords,  "📝 Registros:      —");

            // Agregar en orden inverso (Dock=Top)
            this.grpStats.Controls.Add(this.lblStatQuality);
            this.grpStats.Controls.Add(this.lblStatFixed);
            this.grpStats.Controls.Add(this.lblStatNulls);
            this.grpStats.Controls.Add(this.lblStatDups);
            this.grpStats.Controls.Add(this.lblStatErrors);
            this.grpStats.Controls.Add(this.lblStatColumns);
            this.grpStats.Controls.Add(this.lblStatRecords);

            // Barra de progreso
            this.progressBar.Dock   = System.Windows.Forms.DockStyle.Top;
            this.progressBar.Height = 18;
            this.progressBar.Minimum = 0;
            this.progressBar.Maximum = 100;
            this.progressBar.Style  = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);

            this.lblProgress.Text      = "Listo";
            this.lblProgress.Font      = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Italic);
            this.lblProgress.ForeColor = System.Drawing.Color.Gray;
            this.lblProgress.Dock      = System.Windows.Forms.DockStyle.Top;
            this.lblProgress.Height    = 18;
            this.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.panelControls.Controls.Add(this.lblProgress);
            this.panelControls.Controls.Add(this.progressBar);
            this.panelControls.Controls.Add(this.grpStats);
            this.panelControls.Controls.Add(this.grpActions);

            this.splitMain.Panel1.Controls.Add(this.panelControls);

            // ----------------------------------------------------------------
            // Panel derecho: splitLeft (grid arriba / reporte abajo)
            // ----------------------------------------------------------------
            ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).BeginInit();
            this.splitLeft.Dock        = System.Windows.Forms.DockStyle.Fill;
            this.splitLeft.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitLeft.SplitterDistance = 400;
            this.splitLeft.Panel1MinSize    = 200;
            this.splitLeft.Panel2MinSize    = 150;

            // DataGridView
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.dataGridView.Dock               = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.AllowUserToAddRows  = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.ReadOnly            = false;
            // Ajustar columnas para que ocupen todo el ancho disponible y evitar scroll horizontal cuando quepan
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.BackgroundColor     = System.Drawing.Color.White;
            this.dataGridView.BorderStyle         = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.dataGridView.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(220, 220, 220);
            this.dataGridView.RowTemplate.Height = 24;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();

            this.splitLeft.Panel1.Controls.Add(this.dataGridView);

            // Panel reporte inferior
            this.panelReport.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.panelReport.Padding   = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.panelReport.BackColor = System.Drawing.Color.White;

            this.lblReportTitle.Text      = "📋  Reporte de errores detectados";
            this.lblReportTitle.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblReportTitle.Dock      = System.Windows.Forms.DockStyle.Top;
            this.lblReportTitle.Height    = 24;
            this.lblReportTitle.Padding   = new System.Windows.Forms.Padding(4, 4, 0, 0);

            this.richTextBoxReport.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxReport.Font      = new System.Drawing.Font("Consolas", 9f);
            this.richTextBoxReport.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.richTextBoxReport.ForeColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.richTextBoxReport.ReadOnly  = true;
            this.richTextBoxReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBoxReport.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            this.panelReport.Controls.Add(this.richTextBoxReport);
            this.panelReport.Controls.Add(this.lblReportTitle);
            this.splitLeft.Panel2.Controls.Add(this.panelReport);
            ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).EndInit();

            this.splitMain.Panel2.Controls.Add(this.splitLeft);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();

            // ----------------------------------------------------------------
            // StatusStrip
            // ----------------------------------------------------------------
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.toolStripStatus.ForeColor = System.Drawing.Color.White;
            this.toolStripStatus.Text      = "Listo  •  Importe un archivo para comenzar";
            this.statusStrip.Items.Add(this.toolStripStatus);

            // ----------------------------------------------------------------
            // Formulario principal
            // ----------------------------------------------------------------
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1280, 800);
            this.MinimumSize         = new System.Drawing.Size(1000, 650);
            this.Text                = "Validación y Corrección de Datasets";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor           = System.Drawing.Color.White;

            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.statusStrip);
        }

        #endregion

        // ----------------------------------------------------------------
        // Declaración de campos del designer
        // ----------------------------------------------------------------
        private System.Windows.Forms.Panel           panelTop;
        private System.Windows.Forms.Label           lblTitle;
        private System.Windows.Forms.Label           lblSubtitle;
        private System.Windows.Forms.Button          btnImport;
        private System.Windows.Forms.Label           lblFile;
        private System.Windows.Forms.SplitContainer  splitMain;
        private System.Windows.Forms.SplitContainer  splitLeft;
        private System.Windows.Forms.Panel           panelControls;
        private System.Windows.Forms.GroupBox        grpActions;
        private System.Windows.Forms.Button          btnAnalyze;
        private System.Windows.Forms.Button          btnAutoFix;
        private System.Windows.Forms.Button          btnRemoveDups;
        private System.Windows.Forms.Button          btnApplyChanges;
        private System.Windows.Forms.Button          btnRevert;
        private System.Windows.Forms.Button          btnExportReport;
        private System.Windows.Forms.Button          btnSaveFile;
        private System.Windows.Forms.GroupBox        grpStats;
        private System.Windows.Forms.Label           lblStatRecords;
        private System.Windows.Forms.Label           lblStatColumns;
        private System.Windows.Forms.Label           lblStatErrors;
        private System.Windows.Forms.Label           lblStatDups;
        private System.Windows.Forms.Label           lblStatNulls;
        private System.Windows.Forms.Label           lblStatFixed;
        private System.Windows.Forms.Label           lblStatQuality;
        private System.Windows.Forms.ProgressBar     progressBar;
        private System.Windows.Forms.Label           lblProgress;
        private System.Windows.Forms.DataGridView    dataGridView;
        private System.Windows.Forms.Panel           panelReport;
        private System.Windows.Forms.Label           lblReportTitle;
        private System.Windows.Forms.RichTextBox     richTextBoxReport;
        private System.Windows.Forms.StatusStrip     statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatus;
    }
}
