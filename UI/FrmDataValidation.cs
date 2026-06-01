using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Xml;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataValidationModule.Cleaners;
using DataValidationModule.Models;
using DataValidationModule.Validators;

namespace DataValidationModule.UI
{
    /// <summary>
    /// Formulario principal del módulo de Validación y Corrección de Datasets.
    ///
    /// Arquitectura:
    ///   - DataValidator  → detecta errores sin modificar datos.
    ///   - DataCleaner    → aplica correcciones automáticas.
    ///   - DatasetImporter→ carga archivos CSV / JSON / XML / Excel.
    ///   - ReportExporter → genera reportes TXT / HTML.
    ///
    /// Flujo típico del usuario:
    ///   1. Importar archivo  →  2. Analizar Dataset  →  3. Corregir/Eliminar Dups
    ///   →  4. Aplicar Cambios  →  5. Exportar Reporte
    /// </summary>
    public partial class FrmDataValidation : Form
    {
        // -------------------------------------------------------------------
        // Estado interno del módulo
        // -------------------------------------------------------------------

        /// <summary>DataTable con el dataset original (siempre inmutable durante la sesión hasta aplicar cambios).</summary>
        private DataTable _originalData;

        /// <summary>DataTable de trabajo utilizado para análisis y correcciones (se puede modificar).</summary>
        private DataTable _workingData;

        /// <summary>DataTable actualmente mostrado en el grid (referencia a originalData o workingData).</summary>
        private DataTable _displayedData;

        /// <summary>Referencia al limpiador activo (creado al importar).</summary>
        private DataCleaner _cleaner;

        /// <summary>Referencia al validador activo.</summary>
        private DataValidator _validator;

        /// <summary>Resultados de la última validación.</summary>
        private List<ValidationResult> _validationResults = new List<ValidationResult>();

        /// <summary>Estadísticas del dataset actual.</summary>
        private DatasetStatistics _stats = new DatasetStatistics();

        /// <summary>Ruta del archivo cargado (para sugerir nombre al exportar).</summary>
        private string _loadedFilePath = "";

        /// <summary>Indica si hay cambios pendientes de aplicar.</summary>
        private bool _hasPendingChanges = false;

        // -------------------------------------------------------------------
        // Constructor
        // -------------------------------------------------------------------

        public FrmDataValidation()
        {
            InitializeComponent();
            WireEvents();
            UpdateButtonStates(fileLoaded: false);
            // Ajustar el splitter en tiempo de ejecución para garantizar proporción 40/60
            this.Shown += FrmDataValidation_Shown;
        }

        private void FrmDataValidation_Shown(object? sender, EventArgs e)
        {
            try
            {
                SetSplitContainerProportion(0.4);
            }
            catch { }
        }

        /// <summary>
        /// Establece la proporción izquierda/derecha del splitMain en tiempo de ejecución.
        /// </summary>
        private void SetSplitContainerProportion(double leftRatio)
        {
            if (leftRatio <= 0 || leftRatio >= 1) return;
            int total = this.ClientSize.Width;
            if (total <= 0) return;
            int desired = (int)Math.Round(total * leftRatio);
            // Respetar mínimo del panel izquierdo
            desired = Math.Max(desired, this.splitMain.Panel1MinSize);
            // No exceder el ancho total
            desired = Math.Min(desired, total - this.splitMain.Panel2MinSize);
            this.splitMain.SplitterDistance = desired;
        }

        // -------------------------------------------------------------------
        // Evento: Guardar archivo (dataset modificado)
        // -------------------------------------------------------------------
        private void BtnSaveFile_Click(object sender, EventArgs e)
        {
            // Preferir guardar la tabla mostrada (si hay workingData con cambios usarla)
            var dtToSave = _hasPendingChanges ? _workingData : _originalData;
            if (dtToSave == null)
            {
                MessageBox.Show("No hay datos para guardar.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Guardar dataset";
                dlg.FileName = Path.GetFileNameWithoutExtension(_loadedFilePath) + "_modified";
                dlg.Filter = "CSV|*.csv|Texto (TXT)|*.txt|HTML|*.html|XML|*.xml|Todos|*.*";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string ext = Path.GetExtension(dlg.FileName).ToLower();
                    if (ext == ".csv")
                    {
                        File.WriteAllText(dlg.FileName, DataTableToCsv(dtToSave), System.Text.Encoding.UTF8);
                    }
                    else if (ext == ".txt")
                    {
                        // Use simple TSV-like representation
                        File.WriteAllText(dlg.FileName, DataTableToTxt(dtToSave), System.Text.Encoding.UTF8);
                    }
                    else if (ext == ".html" || ext == ".htm")
                    {
                        // Reuse report exporter to create an HTML table report
                        ReportExporter.ExportHtml(dlg.FileName, _stats, _validationResults);
                    }
                    else if (ext == ".xml")
                    {
                        DataTableToXml(dtToSave, dlg.FileName);
                    }
                    else
                    {
                        File.WriteAllText(dlg.FileName, DataTableToCsv(dtToSave), System.Text.Encoding.UTF8);
                    }

                    MessageBox.Show($"Archivo guardado: {dlg.FileName}", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar archivo:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string DataTableToCsv(DataTable dt)
        {
            var sb = new System.Text.StringBuilder();
            var cols = dt.Columns.Cast<DataColumn>().Select(c => EscapeCsv(c.ColumnName)).ToArray();
            sb.AppendLine(string.Join(",", cols));
            foreach (DataRow r in dt.Rows)
            {
                var vals = dt.Columns.Cast<DataColumn>().Select(c => EscapeCsv(r[c] == DBNull.Value ? "" : r[c].ToString()));
                sb.AppendLine(string.Join(",", vals));
            }
            return sb.ToString();
        }

        private string DataTableToTxt(DataTable dt)
        {
            var sb = new System.Text.StringBuilder();
            var header = string.Join('\t', dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
            sb.AppendLine(header);
            foreach (DataRow r in dt.Rows)
            {
                var row = string.Join('\t', dt.Columns.Cast<DataColumn>().Select(c => r[c] == DBNull.Value ? "" : r[c].ToString()));
                sb.AppendLine(row);
            }
            return sb.ToString();
        }

        private void DataTableToXml(DataTable dt, string path)
        {
            var ds = new DataSet("DatasetExport");
            ds.Tables.Add(dt.Copy());
            ds.WriteXml(path, XmlWriteMode.WriteSchema);
        }

        private string EscapeCsv(string s)
            => s == null ? "" : (s.Contains(",") || s.Contains("\"") || s.Contains("\n") ? "\"" + s.Replace("\"", "\"\"") + "\"" : s);

        // -------------------------------------------------------------------
        // Conexión de eventos (separado del constructor para claridad)
        // -------------------------------------------------------------------

        private void WireEvents()
        {
            this.btnImport.Click       += BtnImport_Click;
            this.btnAnalyze.Click      += BtnAnalyze_Click;
            this.btnAutoFix.Click      += BtnAutoFix_Click;
            this.btnRemoveDups.Click   += BtnRemoveDups_Click;
            this.btnApplyChanges.Click += BtnApplyChanges_Click;
            this.btnRevert.Click       += BtnRevert_Click;
            this.btnExportReport.Click += BtnExportReport_Click;
            this.btnSaveFile.Click    += BtnSaveFile_Click;
        }

        // -------------------------------------------------------------------
        // Evento: Importar archivo
        // -------------------------------------------------------------------

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title  = "Seleccionar dataset";
                dlg.Filter = "Archivos de datos|*.csv;*.json;*.xml;*.xlsx;*.xls" +
                             "|CSV|*.csv|JSON|*.json|XML|*.xml|Excel|*.xlsx;*.xls|Todos|*.*";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    SetProgress(10, "Leyendo archivo…");
                    Application.DoEvents();

                    _loadedFilePath = dlg.FileName;
                    _originalData   = DatasetImporter.ImportFromFile(_loadedFilePath);
                    _workingData    = _originalData?.Copy();

                    if (_originalData == null || _originalData.Rows.Count == 0)
                    {
                        MessageBox.Show("El archivo está vacío o no contiene datos.",
                            "Archivo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        SetProgress(0, "Listo");
                        return;
                    }

                    // Preparar (no ejecutar correcciones). Cleaner y validator se crearán cuando sean necesarios.
                    _cleaner   = null;
                    _validator = null;

                    // Limpiar estado previo
                    _validationResults.Clear();
                    _stats            = new DatasetStatistics();
                    _hasPendingChanges = false;

                    // Vincular datos al grid: mostrar siempre el dataset original al importar
                    BindGridData(_originalData);

                    // Actualizar UI
                    lblFile.Text = Path.GetFileName(_loadedFilePath);
                    UpdateStatsDisplay();
                    ClearReport();
                    AppendReport($"✅ Archivo cargado correctamente: {Path.GetFileName(_loadedFilePath)}");
                    AppendReport($"   {_originalData.Rows.Count} filas × {_originalData.Columns.Count} columnas");
                    AppendReport($"   Tipos inferidos por columna:");
                    // Mostrar tipos inferidos (usar una copia para no tocar los datos de trabajo)
                    if (_workingData != null)
                    {
                        var tmpValidator = new DataValidator(_workingData.Copy());
                        tmpValidator.InferColumnTypes();
                        foreach (var kvp in tmpValidator.InferredColumnTypes)
                            AppendReport($"     • {kvp.Key}: {kvp.Value}");
                    }

                    UpdateButtonStates(fileLoaded: true);
                    SetProgress(100, "Archivo cargado");
                    SetStatus($"Dataset cargado — {_originalData.Rows.Count} registros, {_originalData.Columns.Count} columnas");
                }
                catch (NotImplementedException niEx)
                {
                    MessageBox.Show(niEx.Message, "Formato no implementado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetProgress(0, "Listo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar el archivo:\n{ex.Message}",
                        "Error de importación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetProgress(0, "Error");
                }
            }
        }

        // -------------------------------------------------------------------
        // Evento: Analizar Dataset
        // -------------------------------------------------------------------

        private async void BtnAnalyze_Click(object sender, EventArgs e)
        {
            if (_workingData == null) return;

            SetProgress(0, "Iniciando análisis…");
            EnableButtons(false);
            ClearReport();

            try
            {
                // Ejecutar validación en hilo secundario para no bloquear la UI
                _validationResults = await Task.Run(() =>
                {
                    // Crear validador sobre una copia para asegurar que no se modifiquen datos
                    _validator = new DataValidator(_workingData.Copy());
                    return _validator.ValidateAll();
                });

                SetProgress(70, "Calculando estadísticas…");

                // Calcular estadísticas
                _stats = new DatasetStatistics
                {
                    TotalRecords    = _workingData.Rows.Count,
                    TotalColumns    = _workingData.Columns.Count,
                    ErrorsFound     = _validationResults.Count,
                    DuplicatesFound = _validationResults.Count(r => r.ErrorType == ErrorType.Duplicate),
                    NullValues      = _validationResults.Count(r => r.ErrorType == ErrorType.NullOrEmpty ||
                                                                     r.ErrorType == ErrorType.RequiredFieldEmpty),
                    CorrectionsApplied = _cleaner?.ChangeLog?.Count ?? 0
                };
                _stats.CalculateQuality();

                // Colorear filas con errores en el grid
                HighlightErrorRows();
                UpdateStatsDisplay();

                // Generar reporte en el RichTextBox
                BuildReport();

                SetProgress(100, "Análisis completado");
                SetStatus($"Análisis completado — {_validationResults.Count} errores encontrados");
            }
            catch (Exception ex)
            {
                AppendReport($"❌ Error durante el análisis: {ex.Message}", Color.Red);
                SetProgress(0, "Error");
            }
            finally
            {
                EnableButtons(true);
            }
        }

        // -------------------------------------------------------------------
        // Evento: Corregir Automáticamente
        // -------------------------------------------------------------------

        private async void BtnAutoFix_Click(object sender, EventArgs e)
        {
            if (_workingData == null) return;

            var confirm = MessageBox.Show(
                "Se aplicarán correcciones automáticas al dataset:\n\n" +
                "• Eliminar espacios innecesarios\n" +
                "• Normalizar formato Título en nombres\n" +
                "• Corregir correos (minúsculas)\n" +
                "• Normalizar fechas (dd/MM/yyyy)\n" +
                "• Limpiar campos numéricos\n" +
                "• Corregir caracteres HTML/especiales\n\n" +
                "¿Desea continuar?",
                "Confirmar corrección automática",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            SetProgress(0, "Aplicando correcciones…");
            EnableButtons(false);

            try
            {
                // Crear cleaner sobre la tabla de trabajo si aún no existe
                if (_cleaner == null) _cleaner = new DataCleaner(_workingData);

                int corrected = await Task.Run(() => _cleaner.FixAll());

                _hasPendingChanges = corrected > 0;
                _stats.CorrectionsApplied = _cleaner.ChangeLog.Count;

                // Mostrar resultados de la tabla de trabajo (corregida)
                BindGridData(_workingData);
                // Forzar refresco completo del grid y aplicar formatos
                RefreshDataGrid(_workingData);
                // Comparar y registrar valores entre DataTable y Grid para depuración
                CompareDataTableAndGrid(_workingData, takeRows: 5);
                UpdateStatsDisplay();

                ClearReport();
                AppendReport($"⚙️ Correcciones automáticas aplicadas: {corrected} cambios", Color.FromArgb(39, 174, 96));
                AppendReport("");

                if (_cleaner.ChangeLog.Count > 0)
                {
                    AppendReport("── Log de cambios ──", Color.FromArgb(100, 149, 237));
                    foreach (var entry in _cleaner.ChangeLog.Take(200))
                        AppendReport("  " + entry);

                    if (_cleaner.ChangeLog.Count > 200)
                        AppendReport($"  ... y {_cleaner.ChangeLog.Count - 200} cambios más.");
                }

                SetProgress(100, $"{corrected} correcciones aplicadas");
                SetStatus($"Corrección automática completada — {corrected} cambios realizados");
            }
            catch (Exception ex)
            {
                AppendReport($"❌ Error durante la corrección: {ex.Message}", Color.Red);
                SetProgress(0, "Error");
            }
            finally
            {
                EnableButtons(true);
            }
        }

        // -------------------------------------------------------------------
        // Evento: Eliminar Duplicados
        // -------------------------------------------------------------------

        private void BtnRemoveDups_Click(object sender, EventArgs e)
        {
            if (_workingData == null) return;

            // Detectar cuántos duplicados hay antes de confirmar
            int dupCount = _validationResults.Count(r => r.ErrorType == ErrorType.Duplicate && r.SuggestedValue == "Eliminar esta fila");

            if (dupCount == 0)
            {
                MessageBox.Show("No se han detectado duplicados en el análisis previo.\n" +
                                "Ejecute primero 'Analizar Dataset'.",
                                "Sin duplicados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Se encontraron {dupCount} filas duplicadas.\n¿Desea eliminarlas?",
                "Eliminar duplicados",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                if (_cleaner == null) _cleaner = new DataCleaner(_workingData);
                int removed = _cleaner.RemoveDuplicates();
                _hasPendingChanges = removed > 0;
                _stats.DuplicatesFound     = 0;
                _stats.CorrectionsApplied += removed;
                _stats.TotalRecords        = _workingData.Rows.Count;
                _stats.CalculateQuality();

                BindGridData(_cleaner.GetCurrentData());
                UpdateStatsDisplay();

                AppendReport($"🗑️ {removed} filas duplicadas eliminadas.", Color.FromArgb(230, 126, 34));
                SetProgress(100, $"{removed} duplicados eliminados");
                SetStatus($"{removed} filas duplicadas eliminadas del dataset");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar duplicados:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------------------
        // Evento: Aplicar Cambios
        // -------------------------------------------------------------------

        private void BtnApplyChanges_Click(object sender, EventArgs e)
        {
            if (!_hasPendingChanges)
            {
                MessageBox.Show("No hay cambios pendientes para aplicar.",
                    "Sin cambios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                $"Los cambios se han aplicado al dataset en memoria.\n\n" +
                $"Total de correcciones realizadas: {_cleaner.ChangeLog.Count}\n\n" +
                "Use 'Exportar Reporte' para guardar el resultado.",
                "Cambios aplicados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Aplicar cambios: aceptar la tabla de trabajo como el dataset original
            _originalData = _workingData.Copy();
            _hasPendingChanges = false;
            SetStatus("Cambios aplicados. Listo para exportar.");
            BindGridData(_originalData);
        }

        // -------------------------------------------------------------------
        // Evento: Revertir Cambios
        // -------------------------------------------------------------------

        private void BtnRevert_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Se revertirán TODOS los cambios y el dataset volverá al estado original.\n¿Continuar?",
                "Revertir cambios",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                // Restaurar la tabla de trabajo desde el original y mostrar el original
                _workingData = _originalData.Copy();
                _cleaner = new DataCleaner(_workingData);
                _hasPendingChanges = false;
                _validationResults.Clear();
                _stats.CorrectionsApplied = 0;

                BindGridData(_originalData);
                UpdateStatsDisplay();

                ClearReport();
                AppendReport("↩️ Dataset revertido al estado original.", Color.FromArgb(127, 140, 141));
                SetProgress(0, "Cambios revertidos");
                SetStatus("Dataset revertido al estado original.");

                // Limpiar colores del grid
                foreach (DataGridViewRow row in dataGridView.Rows)
                    row.DefaultCellStyle.BackColor = Color.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al revertir:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------------------
        // Evento: Exportar Reporte
        // -------------------------------------------------------------------

        private void BtnExportReport_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                string baseName = Path.GetFileNameWithoutExtension(_loadedFilePath) + "_reporte";
                dlg.Title    = "Exportar reporte";
                dlg.FileName = baseName;
                dlg.Filter   = "Reporte HTML|*.html|Reporte de texto|*.txt|Todos|*.*";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string ext = Path.GetExtension(dlg.FileName).ToLower();

                    if (ext == ".html" || ext == ".htm")
                        ReportExporter.ExportHtml(dlg.FileName, _stats, _validationResults);
                    else
                        ReportExporter.ExportTxt(dlg.FileName, _stats, _validationResults, _cleaner?.ChangeLog);

                    MessageBox.Show($"Reporte exportado exitosamente:\n{dlg.FileName}",
                        "Exportación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ofrecer abrir el archivo
                    if (MessageBox.Show("¿Desea abrir el reporte ahora?", "Abrir reporte",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName        = dlg.FileName,
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar el reporte:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // -------------------------------------------------------------------
        // Helpers de UI
        // -------------------------------------------------------------------

        /// <summary>Vincula el DataTable al DataGridView de forma thread-safe.</summary>
        private void BindGridData(DataTable dt)
        {
            if (InvokeRequired) { Invoke((Action<DataTable>)BindGridData, dt); return; }
            _displayedData = dt;
            dataGridView.DataSource = null;
            dataGridView.DataSource = new DataView(dt);

            // Ajustes visuales generales tras bind
            dataGridView.RowHeadersVisible = true;
            dataGridView.RowHeadersWidth = 28;
            dataGridView.ColumnHeadersHeight = 36;
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;

            // Usar Fill para que las columnas ocupen todo el ancho disponible
            dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // Asignar FillWeight relativo para controlar proporciones de ancho entre columnas
            try
            {
                if (dt.Columns.Contains("Vigencia"))
                {
                    var c = dataGridView.Columns["Vigencia"];
                    c.FillWeight = 18; // columna de fecha, más estrecha
                    c.MinimumWidth = 80;
                    c.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
                    c.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dt.Columns.Contains("Zona A"))
                {
                    var c = dataGridView.Columns["Zona A"];
                    c.FillWeight = 22;
                    c.MinimumWidth = 80;
                }
                if (dt.Columns.Contains("Zona B"))
                {
                    var c = dataGridView.Columns["Zona B"];
                    c.FillWeight = 20;
                    c.MinimumWidth = 80;
                }
                if (dt.Columns.Contains("Zona C"))
                {
                    var c = dataGridView.Columns["Zona C"];
                    c.FillWeight = 20;
                    c.MinimumWidth = 80;
                }
                if (dt.Columns.Contains("Zona Fronteriza"))
                {
                    var c = dataGridView.Columns["Zona Fronteriza"];
                    c.FillWeight = 20;
                    c.MinimumWidth = 90;
                }
                // Si hay más columnas, dejar que distribuyan el espacio restante
            }
            catch { }
            if (btnSaveFile != null) btnSaveFile.Enabled = dt != null && dt.Rows.Count > 0;
        }

        /// <summary>
        /// Refresca el DataGridView tras cambios en el DataTable y aplica formatos a columnas de fecha.
        /// </summary>
        private void RefreshDataGrid(DataTable dt)
        {
            if (InvokeRequired) { Invoke((Action<DataTable>)RefreshDataGrid, dt); return; }

            // Rebind para asegurar que los cambios se reflejen
            dataGridView.DataSource = null;
            dataGridView.DataSource = new DataView(dt);

            // Forzar actualización visual
            dataGridView.Refresh();
            dataGridView.Invalidate();
            dataGridView.Update();

            // Aplicar formato visual a columnas que parezcan fechas por nombre
            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                try
                {
                    if (col.Name.IndexOf("fecha", StringComparison.OrdinalIgnoreCase) >= 0
                        || col.Name.IndexOf("date", StringComparison.OrdinalIgnoreCase) >= 0
                        || col.Name.IndexOf("vigencia", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        col.DefaultCellStyle.Format = "dd/MM/yyyy";
                        col.DefaultCellStyle.NullValue = "(null)";
                        col.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
                    }
                }
                catch { }
            }

            // Además forzar que los valores en la tabla pasen a formato dd/MM/yyyy y actualizar celdas visibles
            var dateCols = dataGridView.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Name.IndexOf("fecha", StringComparison.OrdinalIgnoreCase) >= 0
                         || c.Name.IndexOf("date", StringComparison.OrdinalIgnoreCase) >= 0
                         || c.Name.IndexOf("vigencia", StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (dateCols.Count > 0 && dt != null)
            {
                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    foreach (var col in dateCols)
                    {
                        string colName = col.Name;
                        if (!dt.Columns.Contains(colName)) continue;
                        var val = dt.Rows[r][colName];
                        if (val == null || val == DBNull.Value) continue;
                        string s = val.ToString().Trim();
                        if (string.IsNullOrEmpty(s)) continue;

                        DateTime parsed;
                        bool parsedOk = DateTime.TryParse(s, out parsed)
                                        || DateTime.TryParseExact(s, new[] { "yyyy-MM-dd", "yyyy/MM/dd", "dd-MM-yyyy", "dd/MM/yyyy" },
                                            System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out parsed);

                        if (parsedOk)
                        {
                            string normalized = parsed.ToString("dd/MM/yyyy");
                            // Update DataTable value if different
                            if (dt.Rows[r][colName].ToString() != normalized)
                            {
                                dt.Rows[r][colName] = normalized;
                                System.Diagnostics.Debug.WriteLine($"[RefreshDataGrid] Updated DT row {r+1} col {colName}: {normalized}");
                            }

                            // Update grid cell explicitly
                            try
                            {
                                var cell = dataGridView.Rows[r].Cells[colName];
                                if (cell != null && cell.Value?.ToString() != normalized)
                                {
                                    cell.Value = normalized;
                                    System.Diagnostics.Debug.WriteLine($"[RefreshDataGrid] Updated Grid row {r+1} col {colName}: {normalized}");
                                }
                            }
                            catch { }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Imprime trazas comparando los primeros N valores entre el DataTable y el DataGridView para depuración.
        /// </summary>
        private void CompareDataTableAndGrid(DataTable dt, int takeRows = 5)
        {
            int rows = Math.Min(takeRows, dt.Rows.Count);
            for (int r = 0; r < rows; r++)
            {
                foreach (DataColumn c in dt.Columns)
                {
                    var valDt = dt.Rows[r][c];
                    string sDt = valDt == DBNull.Value ? "(NULL)" : valDt.ToString();
                    string sGrid = "(no mostrado)";
                    try
                    {
                        var cell = dataGridView.Rows[r].Cells[c.ColumnName];
                        sGrid = cell?.Value == null ? "(NULL)" : cell.Value.ToString();
                    }
                    catch { }
                    System.Diagnostics.Debug.WriteLine($"[Compare] Fila {r+1} Col {c.ColumnName} -> DataTable: '{sDt}' | Grid: '{sGrid}'");
                }
            }
        }

        /// <summary>Resalta en amarillo/rojo las filas con errores detectados.</summary>
        private void HighlightErrorRows()
        {
            if (_validationResults.Count == 0) return;

            var errorRows = new HashSet<int>(_validationResults.Select(r => r.RowIndex));
            var dupRows   = new HashSet<int>(_validationResults
                .Where(r => r.ErrorType == ErrorType.Duplicate).Select(r => r.RowIndex));

            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                int rowIdx = row.Index;
                if (dupRows.Contains(rowIdx))
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 180);
                else if (errorRows.Contains(rowIdx))
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 200);
            }
        }

        /// <summary>
        /// Construye el texto del reporte de errores en el RichTextBox.
        /// </summary>
        private void BuildReport()
        {
            richTextBoxReport.Clear();
            AppendReport("═══════════════════════════════════════════════════════════", Color.FromArgb(100, 149, 237));
            AppendReport($"  ANÁLISIS DE CALIDAD  •  {DateTime.Now:dd/MM/yyyy HH:mm:ss}", Color.White);
            AppendReport("═══════════════════════════════════════════════════════════", Color.FromArgb(100, 149, 237));
            AppendReport($"  Errores totales: {_stats.ErrorsFound}   |   " +
                         $"Duplicados: {_stats.DuplicatesFound}   |   " +
                         $"Nulos: {_stats.NullValues}   |   " +
                         $"Calidad: {_stats.QualityPercent:F1}%", Color.FromArgb(200, 200, 200));
            AppendReport("");

            if (_validationResults.Count == 0)
            {
                AppendReport("✅ ¡Excelente! No se encontraron errores en el dataset.",
                    Color.FromArgb(39, 174, 96));
                return;
            }

            // Agrupar por tipo de error
            var groups = _validationResults.GroupBy(r => r.ErrorType).OrderBy(g => g.Key);

            foreach (var group in groups)
            {
                AppendReport($"\n── {group.First().ErrorTypeName} ({group.Count()}) ──",
                    Color.FromArgb(100, 149, 237));

                foreach (var err in group.Take(50)) // limitar a 50 por grupo para rendimiento
                {
                    AppendReport($"  [F{err.RowIndex + 1}][{err.ColumnName}]  {err.CurrentValue}",
                        Color.FromArgb(255, 160, 122));
                    AppendReport($"    → {err.Description}", Color.FromArgb(200, 200, 200));
                    if (!string.IsNullOrEmpty(err.SuggestedValue))
                        AppendReport($"    💡 {err.SuggestedValue}", Color.FromArgb(144, 238, 144));
                }

                if (group.Count() > 50)
                    AppendReport($"  ... y {group.Count() - 50} errores más del mismo tipo.",
                        Color.FromArgb(150, 150, 150));
            }
        }

        /// <summary>Agrega una línea al RichTextBox de reporte con color opcional.</summary>
        private void AppendReport(string text, Color? color = null)
        {
            richTextBoxReport.SelectionColor = color ?? Color.FromArgb(230, 230, 230);
            richTextBoxReport.AppendText(text + "\n");
            richTextBoxReport.ScrollToCaret();
        }

        private void ClearReport() => richTextBoxReport.Clear();

        /// <summary>Actualiza las etiquetas de estadísticas del panel izquierdo.</summary>
        private void UpdateStatsDisplay()
        {
            var dt = _displayedData ?? ( _originalData ?? _workingData );
            _stats.TotalRecords  = dt?.Rows.Count ?? 0;
            _stats.TotalColumns  = dt?.Columns.Count ?? 0;

            lblStatRecords.Text = $"📝 Registros:      {_stats.TotalRecords}";
            lblStatColumns.Text = $"📋 Columnas:       {_stats.TotalColumns}";
            lblStatErrors.Text  = $"❌ Errores:        {_stats.ErrorsFound}";
            lblStatDups.Text    = $"♻️  Duplicados:     {_stats.DuplicatesFound}";
            lblStatNulls.Text   = $"⬜ Nulos:          {_stats.NullValues}";
            lblStatFixed.Text   = $"✅ Correcciones:  {_stats.CorrectionsApplied}";
            lblStatQuality.Text = $"📊 Calidad:        {_stats.QualityPercent:F1}%";

            // Color del indicador de calidad
            lblStatQuality.ForeColor = _stats.QualityPercent >= 80 ? Color.FromArgb(39, 174, 96)
                                     : _stats.QualityPercent >= 50 ? Color.FromArgb(230, 126, 34)
                                     : Color.FromArgb(192, 57, 43);
        }

        /// <summary>Actualiza la barra de progreso y el label de estado.</summary>
        private void SetProgress(int value, string message)
        {
            progressBar.Value  = Math.Min(Math.Max(value, 0), 100);
            lblProgress.Text   = message;
            Application.DoEvents();
        }

        /// <summary>Actualiza el StatusStrip inferior.</summary>
        private void SetStatus(string message)
            => toolStripStatus.Text = message;

        /// <summary>Habilita o deshabilita todos los botones de acción.</summary>
        private void EnableButtons(bool enabled)
        {
            var hasData = _originalData != null;
            btnAnalyze.Enabled      = enabled && hasData;
            btnAutoFix.Enabled      = enabled && hasData;
            btnRemoveDups.Enabled   = enabled && hasData;
            btnApplyChanges.Enabled = enabled && hasData;
            btnRevert.Enabled       = enabled && hasData;
            btnExportReport.Enabled = enabled && hasData;
            // Habilitar botón Guardar si hay datos (original o working)
            if (btnSaveFile != null)
                btnSaveFile.Enabled = enabled && hasData;
            btnImport.Enabled       = enabled;
        }

        /// <summary>Establece el estado inicial de los botones al cargar (sin archivo).</summary>
        private void UpdateButtonStates(bool fileLoaded)
        {
            btnAnalyze.Enabled      = fileLoaded;
            btnAutoFix.Enabled      = fileLoaded;
            btnRemoveDups.Enabled   = fileLoaded;
            btnApplyChanges.Enabled = fileLoaded;
            btnRevert.Enabled       = fileLoaded;
            btnExportReport.Enabled = fileLoaded;
            if (btnSaveFile != null) btnSaveFile.Enabled = fileLoaded;
        }
    }
}
