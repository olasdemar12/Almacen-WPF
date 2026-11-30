.headers on
.mode column
PRAGMA user_version;
PRAGMA integrity_check;
PRAGMA foreign_key_check;
SELECT COUNT(*) AS MismatchedStock FROM AcademicStockReconciliation WHERE abs(Difference)>0.0000001;
SELECT COUNT(*) AS InvalidReturnExit FROM SupplierReturns r JOIN Incidents i ON i.IdIncident=r.IdIncident LEFT JOIN MovementDetails d ON d.IdMovementDetail=r.ExitDetailId LEFT JOIN TransactionHistory t ON t.IdMovement=d.IdMovement WHERE (i.Origin='Piso' AND r.ExitDetailId IS NOT NULL) OR (i.Origin='Almacen' AND r.State<>'Pendiente' AND (d.IdMovementDetail IS NULL OR d.IdLot<>i.IdLot OR abs(d.QuantityChange+i.Quantity)>0.0000001 OR t.TypeMovement<>'Salida' OR t.Confirmed<>1));
SELECT COUNT(*) AS InvalidReplacement FROM ReturnReplacements z JOIN SupplierReturns r ON r.IdReturn=z.IdReturn JOIN Incidents i ON i.IdIncident=r.IdIncident JOIN TransactionHistory t ON t.IdMovement=z.IdMovement WHERE t.TypeMovement<>'Entrada' OR t.Confirmed<>1 OR t.IdProduct<>i.IdProduct OR t.IdSupplier IS NOT i.IdSupplier OR abs(t.Quantity-z.Quantity)>0.0000001 OR NOT EXISTS(SELECT 1 FROM MovementDetails d WHERE d.IdMovement=z.IdMovement AND abs(d.QuantityChange-z.Quantity)<0.0000001);
SELECT COUNT(*) AS InvalidReplacementState FROM AcademicReturns WHERE Repuesto>Cantidad+0.0000001 OR (Estado='Repuesta' AND abs(Repuesto-Cantidad)>0.0000001) OR (Estado IN ('Pendiente','Rechazada') AND Repuesto<>0);
SELECT COUNT(*) AS Photos,COALESCE(SUM(length(Content)),0) AS PhotoBytes FROM ReturnEvidence;
SELECT Folio,Producto,Origen,Cantidad,Estado,Repuesto,FolioSalida FROM AcademicReturns;
