using Almacen_Sistema.MVVM.Models.Lots;
using Almacen_Sistema.Services.Data.Lots;
using Microsoft.Data.Sqlite;

namespace Almacen_Sistema.Services.Lots;

public sealed class LotService
{
    public const int AlertDays = 7;
    private readonly LotRepository repository;
    public LotService(LotRepository repository) => this.repository=repository;
    public List<LotProduct> GetProducts() => repository.GetProducts();
    public List<Lot> GetLots(int productId) => repository.GetLots(productId,DateTime.Today,AlertDays);
    public void SetPolicy(int productId,bool requires) => repository.SetPolicy(productId,requires);
    public void CreateEmptyLot(int productId,string? code,DateTime? expiry,string? notes)
    {
        code=code?.Trim()??"";
        if(code.Length==0 || code.Length>80) throw new ArgumentException("Introduce un código de lote de 1 a 80 caracteres.");
        if(code.StartsWith("MIGRADO-",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("El prefijo MIGRADO- se reserva para saldos heredados.");
        try { repository.CreateEmptyLot(productId,code,expiry,notes?.Trim()??""); }
        catch(SqliteException ex) when(ex.SqliteExtendedErrorCode==2067) { throw new InvalidOperationException("Ya existe un lote con ese código para este producto.",ex); }
    }
    public Lot? RecommendFefo(IEnumerable<Lot> lots) => lots.Where(l=>l.Quantity>0 && l.ExpirationDate.HasValue && l.ExpirationDate.Value.Date>=DateTime.Today).OrderBy(l=>l.ExpirationDate).ThenBy(l=>l.IdLot).FirstOrDefault();
}
