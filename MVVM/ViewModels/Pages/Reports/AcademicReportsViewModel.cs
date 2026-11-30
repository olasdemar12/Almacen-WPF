using Almacen_Sistema.Services.Reports;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Reports;

public partial class AcademicReportsViewModel : ObservableObject
{
    private readonly AcademicReportService _service=new();
    private DataTable? _last;
    private string _lastReport="";
    public string[] Reports => AcademicReportService.ReportNames;
    public string[] MovementKinds {get;}=["Todos","Entrada","Salida","Ajuste","Piso directo","Devolución"];
    [ObservableProperty] private string selectedReport=AcademicReportService.Stock;
    [ObservableProperty] private DateTime? startDate;
    [ObservableProperty] private DateTime? endDate;
    [ObservableProperty] private string selectedKind="Todos";
    [ObservableProperty] private string search="";
    [ObservableProperty] private string alertDays="7";
    [ObservableProperty] private bool includeInactive=true;
    [ObservableProperty] private DataView? rows;
    [ObservableProperty] private string status="Selecciona un reporte y pulsa Generar.";
    [ObservableProperty] private string summary="";
    [ObservableProperty] private bool canExport;
    public bool UsesPeriod => SelectedReport is AcademicReportService.Entries or AcademicReportService.Exits or AcademicReportService.History or AcademicReportService.RegisteredExpired or AcademicReportService.Returns;
    public bool UsesKind => SelectedReport==AcademicReportService.History;
    public bool UsesDays => SelectedReport==AcademicReportService.Expiring;
    public bool UsesInactive => SelectedReport is AcademicReportService.Stock or AcademicReportService.Expiring or AcademicReportService.Expired;
    public AcademicReportsViewModel(){ Generate(); }
    partial void OnSelectedReportChanged(string value){ OnPropertyChanged(nameof(UsesPeriod)); OnPropertyChanged(nameof(UsesKind)); OnPropertyChanged(nameof(UsesDays)); OnPropertyChanged(nameof(UsesInactive)); Invalidate(); }
    partial void OnStartDateChanged(DateTime? value)=>Invalidate();
    partial void OnEndDateChanged(DateTime? value)=>Invalidate();
    partial void OnSelectedKindChanged(string value)=>Invalidate();
    partial void OnSearchChanged(string value)=>Invalidate();
    partial void OnAlertDaysChanged(string value)=>Invalidate();
    partial void OnIncludeInactiveChanged(bool value)=>Invalidate();
    private void Invalidate(){ Rows=null; _last=null; CanExport=false; Summary=""; Status="Filtros modificados. Pulsa Generar para actualizar."; }
    [RelayCommand] private void Generate()
    {
        Invalidate();
        try
        {
            int days=7;
            if(UsesDays && (!int.TryParse(AlertDays,out days)||days<0||days>365)) throw new ArgumentException("Indica de 0 a 365 días.");
            var today=DateTime.Today;
            _last=_service.Query(SelectedReport,UsesPeriod?StartDate:null,UsesPeriod?EndDate:null,SelectedKind,Search,days,IncludeInactive,today);
            _lastReport=SelectedReport; Rows=_last.DefaultView; CanExport=_last.Rows.Count>0;
            Summary=$"{_lastReport} · {_last.Rows.Count} registros · corte {today:dd/MM/yyyy}";
            if(UsesPeriod) Summary+=$" · {(StartDate?.ToString("dd/MM/yyyy")??"Sin inicio")} a {(EndDate?.ToString("dd/MM/yyyy")??"Sin fin")}";
            if(UsesDays) Summary+=$" · horizonte {days} días";
            Status=_last.Rows.Count==0?"No hay registros para estos filtros.":"Consulta generada. Las cantidades corresponden a la unidad de cada producto.";
        }
        catch(Exception ex){ Status="No se pudo generar el reporte: "+ex.Message; }
    }
    [RelayCommand] private void Clear(){ StartDate=null; EndDate=null; SelectedKind="Todos"; Search=""; AlertDays="7"; IncludeInactive=true; Generate(); }
    [RelayCommand] private void Export()
    {
        if(_last is null || !CanExport) return;
        var dialog=new SaveFileDialog { Filter="Archivo CSV (*.csv)|*.csv", DefaultExt=".csv", AddExtension=true, FileName=$"StockMaster-{DateTime.Now:yyyyMMdd-HHmmss}.csv" };
        if(dialog.ShowDialog()!=true) return;
        try
        {
            using var w=new StreamWriter(dialog.FileName,false,new UTF8Encoding(true));
            w.WriteLine(string.Join(",",_last.Columns.Cast<DataColumn>().Select(c=>Csv(c.ColumnName))));
            foreach(DataRow row in _last.Rows) w.WriteLine(string.Join(",",row.ItemArray.Select(Csv)));
            Status="CSV exportado: "+dialog.FileName;
        }
        catch(Exception ex){ Status="No se pudo exportar: "+ex.Message; }
    }
    private static string Csv(object? value)
    {
        var text=value is null or DBNull?"":Convert.ToString(value,CultureInfo.InvariantCulture)??"";
        if(value is string && text.TrimStart().Length>0 && "=+-@\t\r\n".Contains(text.TrimStart()[0])) text="'"+text;
        return "\""+text.Replace("\"","\"\"")+"\"";
    }
}
