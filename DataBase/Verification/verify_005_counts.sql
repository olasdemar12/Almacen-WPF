.headers on
.mode column
PRAGMA integrity_check;
PRAGMA foreign_key_check;
SELECT COUNT(*) AS MismatchedStock FROM AcademicStockReconciliation WHERE abs(Difference)>0.0000001;
SELECT c.IdCount,l.LotCode,d.SystemQuantity,d.PhysicalQuantity,d.PhysicalQuantity-d.SystemQuantity AS Difference,t.Folio,d.Reason
FROM Counts c JOIN CountDetails d ON d.IdCount=c.IdCount JOIN Lots l ON l.IdLot=d.IdLot LEFT JOIN TransactionHistory t ON t.IdMovement=d.AdjustmentMovementId ORDER BY c.IdCount DESC;
SELECT COUNT(*) AS InconsistentLotLedger FROM Lots l WHERE abs(l.Quantity-l.OpeningQuantity-COALESCE((SELECT SUM(d.QuantityChange) FROM MovementDetails d WHERE d.IdLot=l.IdLot),0))>0.0000001;
SELECT COUNT(*) AS InconsistentAdjustments FROM CountDetails cd LEFT JOIN TransactionHistory t ON t.IdMovement=cd.AdjustmentMovementId LEFT JOIN MovementDetails md ON md.IdMovement=t.IdMovement AND md.IdLot=cd.IdLot WHERE cd.AdjustmentMovementId IS NOT NULL AND (md.IdMovementDetail IS NULL OR t.TypeMovement<>'Ajuste' OR t.Confirmed<>1 OR abs(md.QuantityBefore-cd.SystemQuantity)>0.0000001 OR abs(md.QuantityAfter-cd.PhysicalQuantity)>0.0000001 OR abs(md.QuantityChange-(cd.PhysicalQuantity-cd.SystemQuantity))>0.0000001);
