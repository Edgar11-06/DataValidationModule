# DataValidationModule
## Módulo de Validación y Corrección de Datasets

---

### ¿Qué es esto?

Módulo profesional para **Windows Forms** (C#) que analiza datasets importados desde
archivos **CSV, JSON, XML y Excel**, detecta problemas de calidad y permite corregirlos
automáticamente antes de migrarlos a una base de datos.

---

## Estructura de archivos

```
DataValidationModule/
│
├── DataValidationModule.csproj     ← Proyecto (compatble .NET 8 / .NET Framework)
├── Program.cs                      ← Punto de entrada (standalone)
├── DatasetImporter.cs              ← Lector de archivos CSV, JSON, XML, Excel
├── ReportExporter.cs               ← Generador de reportes HTML y TXT
│
├── Models/
│   └── ValidationResult.cs        ← Clases ValidationResult + DatasetStatistics
│
├── Validators/
│   └── DataValidator.cs           ← Clase DataValidator (10 tipos de validación)
│
├── Cleaners/
│   └── DataCleaner.cs             ← Clase DataCleaner (7 métodos de corrección)
│
├── UI/
│   ├── FrmDataValidation.cs       ← Lógica del formulario
│   └── FrmDataValidation.Designer.cs ← Diseño de controles
│
└── SampleData/
    ├── sample_dataset.csv         ← Dataset de prueba con errores intencionales
    └── sample_dataset.json        ← Dataset JSON de prueba
```

---

## Integración en un proyecto existente (Visual Studio)

### Opción A: Agregar archivos individualmente

1. En Visual Studio, clic derecho sobre el proyecto → **Agregar → Elemento existente**
2. Seleccionar todos los archivos `.cs` manteniendo la estructura de carpetas
3. Ajustar el namespace si su proyecto usa uno diferente (buscar `DataValidationModule`)

### Opción B: Abrir como proyecto independiente

1. **Archivo → Abrir → Proyecto/Solución** → seleccionar `DataValidationModule.csproj`
2. Compilar con **Ctrl+Shift+B**
3. Ejecutar con **F5**

### Opción C: Integrar como Form en una solución existente

```csharp
// Desde cualquier formulario o menú de su aplicación:
using DataValidationModule.UI;

private void btnAbrirValidador_Click(object sender, EventArgs e)
{
    var frmValidacion = new FrmDataValidation();
    frmValidacion.ShowDialog(this);
    // O usar .Show() para modo no modal
}
```

---

## Requisitos

| Plataforma | Configuración |
|---|---|
| **.NET 8 (recomendado)** | `<TargetFramework>net8.0-windows</TargetFramework>` |
| **.NET Framework 4.7.2+** | Cambiar a `<TargetFramework>net472</TargetFramework>` en el .csproj |

> **Windows Forms** debe estar habilitado en el proyecto (`<UseWindowsForms>true</UseWindowsForms>`).

---

## Soporte para archivos Excel (.xlsx)

Por defecto, la importación de Excel lanza una excepción informativa.
Para habilitarla, instale el paquete NuGet **NPOI**:

```bash
dotnet add package NPOI
```

Luego, en `DatasetImporter.cs`, descomente el bloque marcado como **OPCIÓN A: NPOI**.

---

## Flujo de uso

```
1. Clic "📂 Importar Archivo"
        ↓
2. Clic "🔍 Analizar Dataset"
   → El grid resalta filas con errores
   → El panel inferior muestra el reporte detallado
   → Las estadísticas se actualizan automáticamente
        ↓
3. Clic "⚙️ Corregir Automáticamente"   (opcional)
   → Aplica las 7 correcciones automáticas
   → Muestra log de cambios
        ↓
4. Clic "🗑️ Eliminar Duplicados"         (opcional)
        ↓
5. Clic "✅ Aplicar Cambios"
        ↓
6. Clic "📄 Exportar Reporte" → HTML o TXT
```

---

## Validaciones implementadas

| # | Validación | Clase método |
|---|---|---|
| 1 | Valores nulos o vacíos | `ValidateNulls()` |
| 2 | Registros duplicados | `ValidateDuplicates()` |
| 3 | Correos electrónicos inválidos | `ValidateEmails()` |
| 4 | Fechas inválidas | `ValidateDates()` |
| 5 | Campos numéricos con texto | `ValidateNumericColumns()` |
| 6 | Espacios al inicio/final | `ValidateLeadingTrailingSpaces()` |
| 7 | Caracteres especiales sospechosos | `ValidateSuspiciousChars()` |
| 8 | Campos obligatorios vacíos | `ValidateRequiredFields()` |
| 9 | Longitud máxima excedida | `ValidateFieldLengths()` |
| 10 | Detección automática de tipo de dato | `InferColumnTypes()` |

## Correcciones automáticas

| Método | Acción |
|---|---|
| `TrimSpaces()` | Elimina espacios al inicio/final |
| `NormalizeText()` | Formato Título en campos de nombre |
| `FixEmails()` | Convierte correos a minúsculas |
| `FixDates()` | Normaliza fechas a `dd/MM/yyyy` |
| `FixNumericFields()` | Extrae parte numérica de texto mixto |
| `FixSpecialChars()` | Corrige entidades HTML y caracteres de control |
| `ReplaceNullValues()` | Reemplaza vacíos por valor predeterminado |
| `RemoveDuplicates()` | Elimina filas idénticas |

---

## Personalización avanzada

### Campos obligatorios personalizados

```csharp
_validator.RequiredFields = new List<string> { "Nombre", "Email", "RFC" };
```

### Longitudes máximas por columna

```csharp
_validator.MaxLengths = new Dictionary<string, int>
{
    { "RFC",    13 },
    { "CURP",   18 },
    { "Nombre", 100 }
};
```

### Valor de reemplazo de nulos personalizado

```csharp
int corregidos = _cleaner.ReplaceNullValues("SIN DATO");
```

---

## Archivos de muestra incluidos

- `SampleData/sample_dataset.csv` — CSV con 15 filas con errores intencionales (duplicados, correos inválidos, fechas incorrectas, texto en campos numéricos, espacios, caracteres especiales).
- `SampleData/sample_dataset.json` — Versión JSON del mismo dataset.

---

*DataValidationModule v1.0 — Módulo de calidad de datos para Windows Forms*
