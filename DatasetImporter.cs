using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Xml;

namespace DataValidationModule
{
    /// <summary>
    /// Clase utilitaria para importar datasets desde diferentes formatos de archivo.
    /// Soporta: CSV, JSON (array plano), XML y Excel (.xlsx mediante NPOI / interop opcional).
    ///
    /// Uso:
    ///   DataTable dt = DatasetImporter.ImportFromFile("datos.csv");
    /// </summary>
    public static class DatasetImporter
    {
        // -------------------------------------------------------------------
        // Método principal de despacho
        // -------------------------------------------------------------------

        /// <summary>
        /// Detecta la extensión del archivo y delega al importador correspondiente.
        /// </summary>
        /// <param name="filePath">Ruta completa al archivo.</param>
        /// <returns>DataTable con los datos importados.</returns>
        public static DataTable ImportFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"No se encontró el archivo: {filePath}");

            string ext = Path.GetExtension(filePath).ToLowerInvariant();

            switch (ext)
            {
                case ".csv":  return ImportCsv(filePath);
                case ".json": return ImportJson(filePath);
                case ".xml":  return ImportXml(filePath);
                case ".xlsx":
                case ".xls":  return ImportExcel(filePath);
                default:
                    throw new NotSupportedException(
                        $"Formato '{ext}' no soportado. Use CSV, JSON, XML o Excel.");
            }
        }

        // -------------------------------------------------------------------
        // Importador CSV
        // -------------------------------------------------------------------

        /// <summary>
        /// Importa un archivo CSV (separado por coma o punto y coma).
        /// La primera fila se trata como encabezado de columnas.
        /// Soporta valores entre comillas con comas internas.
        /// </summary>
        public static DataTable ImportCsv(string filePath, char delimiter = '\0')
        {
            var dt = new DataTable(Path.GetFileNameWithoutExtension(filePath));

            using (var reader = new StreamReader(filePath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
            {
                string headerLine = reader.ReadLine();
                if (headerLine == null) return dt;

                // Auto-detectar delimitador
                if (delimiter == '\0')
                    delimiter = headerLine.Contains(';') ? ';' : ',';

                var headers = ParseCsvLine(headerLine, delimiter);
                foreach (var h in headers)
                    dt.Columns.Add(h.Trim('"').Trim());

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var fields = ParseCsvLine(line, delimiter);

                    var row = dt.NewRow();
                    for (int i = 0; i < dt.Columns.Count; i++)
                        row[i] = i < fields.Count ? fields[i].Trim('"') : string.Empty;

                    dt.Rows.Add(row);
                }
            }
            return dt;
        }

        // -------------------------------------------------------------------
        // Importador JSON (array plano de objetos)
        // -------------------------------------------------------------------

        /// <summary>
        /// Importa un archivo JSON con formato de array plano de objetos:
        /// [ { "col1": "val1", "col2": "val2" }, ... ]
        ///
        /// Nota: Implementación manual sin dependencias externas.
        /// Para JSON complejo, considere usar Newtonsoft.Json.
        /// </summary>
        public static DataTable ImportJson(string filePath)
        {
            var dt      = new DataTable(Path.GetFileNameWithoutExtension(filePath));
            string json = File.ReadAllText(filePath, Encoding.UTF8).Trim();

            // Simplificado: parsear array de objetos con regex básico
            // Para producción compleja, usar Newtonsoft.Json
            try
            {
                var rows = ExtractJsonObjects(json);
                if (rows.Count == 0) return dt;

                // Crear columnas desde las claves del primer objeto
                foreach (var key in rows[0].Keys)
                    dt.Columns.Add(key);

                // Agregar filas
                foreach (var obj in rows)
                {
                    var row = dt.NewRow();
                    foreach (var col in dt.Columns)
                        row[col.ToString()] = obj.ContainsKey(col.ToString())
                            ? obj[col.ToString()] : string.Empty;
                    dt.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"Error al parsear JSON: {ex.Message}", ex);
            }
            return dt;
        }

        // -------------------------------------------------------------------
        // Importador XML
        // -------------------------------------------------------------------

        /// <summary>
        /// Importa un archivo XML. Asume estructura:
        ///   &lt;Root&gt;
        ///     &lt;Row&gt;&lt;Col1&gt;val&lt;/Col1&gt;&lt;Col2&gt;val&lt;/Col2&gt;&lt;/Row&gt;
        ///     ...
        ///   &lt;/Root&gt;
        /// </summary>
        public static DataTable ImportXml(string filePath)
        {
            var dt  = new DataTable(Path.GetFileNameWithoutExtension(filePath));
            var doc = new XmlDocument();
            doc.Load(filePath);

            XmlNodeList rows = doc.DocumentElement?.ChildNodes;
            if (rows == null || rows.Count == 0) return dt;

            // Crear columnas desde el primer registro
            foreach (XmlNode child in rows[0].ChildNodes)
                if (dt.Columns.IndexOf(child.Name) < 0)
                    dt.Columns.Add(child.Name);

            // Agregar filas
            foreach (XmlNode rowNode in rows)
            {
                var row = dt.NewRow();
                foreach (XmlNode cell in rowNode.ChildNodes)
                {
                    if (dt.Columns.Contains(cell.Name))
                        row[cell.Name] = cell.InnerText;
                }
                dt.Rows.Add(row);
            }
            return dt;
        }

        // -------------------------------------------------------------------
        // Importador Excel
        // -------------------------------------------------------------------

        /// <summary>
        /// Importa un archivo Excel (.xlsx/.xls).
        ///
        /// OPCIONES DE IMPLEMENTACIÓN:
        /// 1. Si tiene NPOI instalado (NuGet: NPOI):
        ///    - Descomentar el bloque NPOI abajo.
        /// 2. Si tiene Microsoft.Office.Interop.Excel:
        ///    - Descomentar el bloque Interop abajo.
        /// 3. Sin dependencias: se convierte externamente o se usa CSV.
        ///
        /// Por defecto lanza NotImplementedException con instrucciones claras.
        /// </summary>
        public static DataTable ImportExcel(string filePath)
        {
            // ----------------------------------------------------------------
            // OPCIÓN A: NPOI (recomendado — sin dependencia de Office)
            // NuGet: Install-Package NPOI
            // ----------------------------------------------------------------
            // using NPOI.SS.UserModel;
            // using NPOI.XSSF.UserModel;
            // using NPOI.HSSF.UserModel;
            //
            // IWorkbook workbook;
            // using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            // {
            //     workbook = Path.GetExtension(filePath).ToLower() == ".xlsx"
            //                ? (IWorkbook) new XSSFWorkbook(fs)
            //                : (IWorkbook) new HSSFWorkbook(fs);
            // }
            // var sheet = workbook.GetSheetAt(0);
            // var dt    = new DataTable();
            // var header = sheet.GetRow(0);
            // foreach (var cell in header.Cells)
            //     dt.Columns.Add(cell.StringCellValue ?? $"Columna{cell.ColumnIndex}");
            // for (int r = 1; r <= sheet.LastRowNum; r++)
            // {
            //     var xlRow = sheet.GetRow(r);
            //     if (xlRow == null) continue;
            //     var row = dt.NewRow();
            //     for (int c = 0; c < dt.Columns.Count; c++)
            //     {
            //         var cell = xlRow.GetCell(c);
            //         row[c]   = cell?.ToString() ?? "";
            //     }
            //     dt.Rows.Add(row);
            // }
            // return dt;
            // ----------------------------------------------------------------

            throw new NotImplementedException(
                "Para importar Excel, instale el paquete NuGet 'NPOI' y descomente el bloque " +
                "NPOI en DatasetImporter.ImportExcel(). Alternativamente exporte a CSV primero.");
        }

        // -------------------------------------------------------------------
        // Helpers internos
        // -------------------------------------------------------------------

        /// <summary>
        /// Parsea una línea CSV respetando comillas dobles y delimitadores internos.
        /// </summary>
        private static List<string> ParseCsvLine(string line, char delimiter)
        {
            var fields  = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"'); // comilla escapada
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == delimiter && !inQuotes)
                {
                    fields.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            fields.Add(current.ToString());
            return fields;
        }

        /// <summary>
        /// Extrae objetos JSON de un array plano de forma manual (sin dependencias).
        /// Soporta valores string, número y booleano a nivel raíz del objeto.
        /// </summary>
        private static List<Dictionary<string, string>> ExtractJsonObjects(string json)
        {
            var results = new List<Dictionary<string, string>>();

            // Remover el array exterior [ ... ]
            int start = json.IndexOf('[');
            int end   = json.LastIndexOf(']');
            if (start < 0 || end < 0) return results;

            string content = json.Substring(start + 1, end - start - 1);

            // Extraer objetos individuales { ... }
            int depth    = 0;
            int objStart = -1;

            for (int i = 0; i < content.Length; i++)
            {
                if (content[i] == '{') { if (depth++ == 0) objStart = i; }
                else if (content[i] == '}')
                {
                    if (--depth == 0 && objStart >= 0)
                    {
                        string objStr = content.Substring(objStart, i - objStart + 1);
                        var obj = ParseJsonObject(objStr);
                        results.Add(obj);
                        objStart = -1;
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// Parsea un objeto JSON simple { "key": "value", ... } en un diccionario.
        /// </summary>
        private static Dictionary<string, string> ParseJsonObject(string obj)
        {
            var dict  = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            // Regex para capturar pares "clave": "valor" o "clave": valor
            var regex = new System.Text.RegularExpressions.Regex(
                @"""(?<key>[^""]+)""\s*:\s*(?:""(?<val>[^""]*)""|(?<val>[^,}\s]+))");

            foreach (System.Text.RegularExpressions.Match m in regex.Matches(obj))
                dict[m.Groups["key"].Value] = m.Groups["val"].Value;

            return dict;
        }
    }
}
