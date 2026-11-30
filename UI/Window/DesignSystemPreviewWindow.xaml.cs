using System.Windows;
using System.Windows.Input;

namespace Almacen_Sistema.UI.Window;

// Vista de prueba aislada. No accede a servicios, repositorios ni SQLite.
public partial class DesignSystemPreviewWindow : System.Windows.Window
{
    private readonly SampleRow[] _sampleRows =
    {
        new("Leche UHT", "L24", "12 pzas.", "Normal"),
        new("Leche deslactosada", "L25", "6 pzas.", "Normal"),
        new("Arroz 1 kg", "L31", "3 pzas.", "Stock bajo"),
        new("Yogur", "L40", "0 pzas.", "Agotado"),
        new("Aceite vegetal", "L42", "24 pzas.", "Normal"),
        new("Galletas", "L45", "8 pzas.", "Por caducar")
    };

    public DesignSystemPreviewWindow()
    {
        InitializeComponent();
        ApplySampleSearch();
    }

    private void SampleSearch_Click(object sender, RoutedEventArgs e) => ApplySampleSearch();

    private void ResetSampleSearch_Click(object sender, RoutedEventArgs e)
    {
        SampleSearch.Clear();
        ApplySampleSearch();
    }

    private void SampleSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        ApplySampleSearch();
    }

    private void ApplySampleSearch()
    {
        string term = SampleSearch.Text.Trim();
        var result = _sampleRows.Where(row =>
            new[] { row.Product, row.Lot, row.Quantity, row.State }
                .Any(value => value.Contains(term, StringComparison.CurrentCultureIgnoreCase)))
            .ToArray();
        SampleGrid.ItemsSource = result;
        TableStatus.Text = $"{result.Length} de {_sampleRows.Length} registros de ejemplo";
        SearchStatus.Text = result.Length == 0
            ? "No se encontraron registros."
            : $"{result.Length} de {_sampleRows.Length} registros encontrados. Vacía la búsqueda o pulsa Mostrar todos para restablecer.";
    }

    public sealed record SampleRow(string Product, string Lot, string Quantity, string State);
}
