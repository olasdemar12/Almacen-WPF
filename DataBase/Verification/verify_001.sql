.headers on
.mode column
PRAGMA user_version;
PRAGMA integrity_check;
PRAGMA foreign_key_check;
SELECT IdProduct,LotCode,Quantity,OpeningQuantity,IsLegacy,ExpirationDate FROM Lots ORDER BY IdProduct,IdLot;
SELECT IdProduct,LotsQuantity,LegacyQuantity,Difference FROM AcademicStockReconciliation ORDER BY IdProduct;
SELECT IdMovement,Folio,TypeMovement,Quantity,Confirmed FROM TransactionHistory ORDER BY IdMovement;
SELECT COUNT(*) AS MismatchedStock FROM AcademicStockReconciliation WHERE abs(Difference)>0.0000001;
