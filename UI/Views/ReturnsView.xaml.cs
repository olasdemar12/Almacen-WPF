using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Returns;
using Microsoft.Win32;
using System.Data;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Almacen_Sistema.UI.Views;
public partial class ReturnsView : Page
{
    private readonly ReturnService _service=new();
    private readonly int _user;
    private bool _ready;
    public ReturnsView(UserAccess user){_user=user.IdUser;InitializeComponent();_ready=true;Loaded+=(_,_)=>Run(()=>{Products.ItemsSource=_service.Choices("products");Refresh();ApplyOrigin();return "Selecciona un producto.";});}
    private void Run(Func<string> action){try{Status.Text=action();}catch(Exception ex){Status.Text="Error: "+ex.Message;}}
    private static int Choice(ComboBox box)=>box.SelectedItem is ReturnChoice c?c.Id:throw new InvalidOperationException("Selecciona una opción.");
    private static int RowId(DataGrid grid,string name)=>grid.SelectedItem is DataRowView r?Convert.ToInt32(r[name]):throw new InvalidOperationException("Selecciona un registro.");
    private static string Item(ComboBox box)=>(box.SelectedItem as ComboBoxItem)?.Content?.ToString()??"";
    private static decimal Qty(TextBox box){if(decimal.TryParse(box.Text,NumberStyles.AllowDecimalPoint,CultureInfo.CurrentCulture,out var q)||decimal.TryParse(box.Text,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out q))return q;throw new InvalidOperationException("Introduce una cantidad válida sin separador de miles.");}
    private static bool Confirm(string text)=>MessageBox.Show(text,"Stock Master",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes;
    private void ProductChanged(object s,SelectionChangedEventArgs e){if(!_ready)return;Run(()=>{Suppliers.ItemsSource=null;Lots.ItemsSource=null;if(Products.SelectedItem is ReturnChoice p){Suppliers.ItemsSource=_service.Choices("suppliers",p.Id);Lots.ItemsSource=_service.Choices("lots",p.Id);}return "Selecciona proveedor y origen.";});}
    private void OriginChanged(object s,SelectionChangedEventArgs e){if(_ready)ApplyOrigin();}
    private void ApplyOrigin(){bool warehouse=Item(Origin)=="Almacen";Lots.IsEnabled=warehouse;LabelLot.IsEnabled=!warehouse;Expiry.IsEnabled=!warehouse;}
    private void Refresh(){IncidentGrid.ItemsSource=_service.Table("incidents").DefaultView;ReturnGrid.ItemsSource=_service.Table("returns").DefaultView;ExpiredGrid.ItemsSource=_service.Table("expired").DefaultView;IncidentPhotos.ItemsSource=null;Events.ItemsSource=null;Replacements.ItemsSource=null;ReturnPhotos.ItemsSource=null;ReplacementLot.ItemsSource=null;}
    private void RefreshClick(object s,RoutedEventArgs e)=>Run(()=>{Refresh();return "Consultas actualizadas.";});
    private void IncidentSelected(object s,SelectionChangedEventArgs e){if(!_ready)return;Run(()=>{IncidentPhotos.ItemsSource=IncidentGrid.SelectedItem is DataRowView?_service.Table("incidentphotos",RowId(IncidentGrid,"IdIncident")).DefaultView:null;return "";});}
    private void ReturnSelected(object s,SelectionChangedEventArgs e){if(!_ready)return;Run(()=>{Events.ItemsSource=null;Replacements.ItemsSource=null;ReturnPhotos.ItemsSource=null;ReplacementLot.ItemsSource=null;ExistingExit.Clear();if(ReturnGrid.SelectedItem is DataRowView r){int id=RowId(ReturnGrid,"IdReturn");Events.ItemsSource=_service.Table("events",id).DefaultView;Replacements.ItemsSource=_service.Table("replacements",id).DefaultView;ReturnPhotos.ItemsSource=_service.Table("returnphotos",id).DefaultView;ReplacementLot.ItemsSource=_service.Choices("lots",Convert.ToInt32(r["IdProduct"]));}return "";});}
    private void RegisterIncident(object s,RoutedEventArgs e)=>Run(()=>{var origin=Item(Origin);var f=_service.Incident(_user,Choice(Products),Choice(Suppliers),origin,origin=="Almacen"?Choice(Lots):null,LabelLot.Text,Expiry.SelectedDate,Item(Reason),Qty(Quantity),IncidentNotes.Text);Quantity.Clear();IncidentNotes.Clear();Refresh();return "Incidencia registrada: "+f+". Sin variación de inventario.";});
    private void CreateReturn(object s,RoutedEventArgs e)=>Run(()=>{int id=RowId(IncidentGrid,"IdIncident");if(!Confirm("¿Crear una devolución pendiente? No se modifica inventario."))return "Cancelado.";var f=_service.CreateReturn(_user,id,ReturnNotes.Text);ReturnNotes.Clear();Refresh();return "Devolución creada: "+f;});
    private void SendReturn(object s,RoutedEventArgs e)=>Run(()=>{int id=RowId(ReturnGrid,"IdReturn");if(!Confirm("¿Confirmar envío? Si proviene del almacén se descontará el saldo o se vinculará la salida indicada. Piso no modifica existencias."))return "Cancelado.";_service.Send(_user,id,ExistingExit.Text,EventNotes.Text);EventNotes.Clear();Refresh();return "Envío registrado.";});
    private void RejectReturn(object s,RoutedEventArgs e)=>Run(()=>{int id=RowId(ReturnGrid,"IdReturn");if(!Confirm("¿Registrar rechazo? No se reincorpora mercancía automáticamente."))return "Cancelado.";_service.Reject(_user,id,EventNotes.Text);EventNotes.Clear();Refresh();return "Rechazo registrado.";});
    private void ReplaceReturn(object s,RoutedEventArgs e)=>Run(()=>{int id=RowId(ReturnGrid,"IdReturn"),lot=Choice(ReplacementLot);decimal q=Qty(ReplacementQty);if(!Confirm($"¿Confirmar entrada de reposición de {q:0.####}?"))return "Cancelado.";_service.Replace(_user,id,lot,q,EventNotes.Text);ReplacementQty.Clear();EventNotes.Clear();Refresh();return "Reposición registrada.";});
    private void AddPhoto(bool isReturn){Run(()=>{int id=RowId(isReturn?ReturnGrid:IncidentGrid,isReturn?"IdReturn":"IdIncident");var d=new OpenFileDialog{Filter="Fotografías JPEG o PNG|*.jpg;*.jpeg;*.png"};if(d.ShowDialog()!=true)return "Cancelado.";if(new FileInfo(d.FileName).Length>10485760)throw new InvalidOperationException("Máximo 10 MiB.");byte[] bytes=File.ReadAllBytes(d.FileName);using var stream=new MemoryStream(bytes);var decoder=BitmapDecoder.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);string media=decoder is PngBitmapDecoder?"image/png":decoder is JpegBitmapDecoder?"image/jpeg":throw new InvalidOperationException("Solo imágenes JPEG y PNG válidas.");_service.Photo(_user,id,isReturn,Path.GetFileName(d.FileName),media,bytes);(isReturn?ReturnPhotos:IncidentPhotos).ItemsSource=_service.Table(isReturn?"returnphotos":"incidentphotos",id).DefaultView;return "Fotografía almacenada dentro de SQLite.";});}
    private void SavePhoto(bool isReturn){Run(()=>{var photo=_service.GetPhoto(RowId(isReturn?ReturnPhotos:IncidentPhotos,"IdEvidence"));var d=new SaveFileDialog{FileName=Path.GetFileName(photo.Name),Filter="Fotografía|*.jpg;*.jpeg;*.png"};if(d.ShowDialog()!=true)return "Cancelado.";File.WriteAllBytes(d.FileName,photo.Bytes);return "Fotografía guardada.";});}
    private void AddIncidentPhoto(object s,RoutedEventArgs e)=>AddPhoto(false);
    private void AddReturnPhoto(object s,RoutedEventArgs e)=>AddPhoto(true);
    private void SaveIncidentPhoto(object s,RoutedEventArgs e)=>SavePhoto(false);
    private void SaveReturnPhoto(object s,RoutedEventArgs e)=>SavePhoto(true);
}
