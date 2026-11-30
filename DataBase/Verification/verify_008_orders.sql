.headers on
.mode column
PRAGMA user_version;
PRAGMA integrity_check;
PRAGMA foreign_key_check;
SELECT o.Folio,p.ProductName,a.Destination,a.OrderedQuantity,round(a.ReceivedQuantity,4) AS ReceivedQuantity,round(max(a.PendingQuantity,0),4) AS Pending,round(max(-a.PendingQuantity,0),4) AS Excess FROM AcademicOrderProgress a JOIN Orders o ON o.IdOrder=a.IdOrder JOIN Products p ON p.IdProduct=a.IdProduct ORDER BY o.IdOrder,a.IdOrderDetail;
SELECT COUNT(*) AS MismatchedStock FROM AcademicStockReconciliation WHERE abs(Difference)>0.0000001;
SELECT COUNT(*) AS InconsistentOrderReceipts FROM ReceiptDetails d JOIN Receipts r ON r.IdReceipt=d.IdReceipt LEFT JOIN OrderDetails o ON o.IdOrderDetail=d.IdOrderDetail WHERE d.IdOrder IS NOT r.IdOrder OR (r.IdOrder IS NOT NULL AND (o.IdOrder IS NOT r.IdOrder OR o.IdProduct IS NOT d.IdProduct OR o.Destination IS NOT d.Destination));
SELECT COUNT(*) AS InconsistentReceiptStock FROM ReceiptDetails d JOIN Receipts r ON r.IdReceipt=d.IdReceipt WHERE r.IdOrder IS NOT NULL AND d.Destination='Almacen' AND abs(d.Quantity-COALESCE((SELECT SUM(m.QuantityChange) FROM TransactionHistory t JOIN MovementDetails m ON m.IdMovement=t.IdMovement WHERE t.IdReceipt=d.IdReceipt AND t.Folio='ENT-'||substr(r.Folio,5)||'-'||d.IdReceiptDetail AND t.Confirmed=1 AND t.TypeMovement='Entrada' AND t.IdProduct=d.IdProduct AND m.IdLot=d.IdLot),0))>0.0000001;
SELECT COUNT(*) AS UnexpectedFloorMovements FROM ReceiptDetails d JOIN Receipts r ON r.IdReceipt=d.IdReceipt WHERE r.IdOrder IS NOT NULL AND d.Destination='Piso' AND NOT EXISTS(SELECT 1 FROM ReceiptDetails a WHERE a.IdReceipt=d.IdReceipt AND a.IdProduct=d.IdProduct AND a.Destination='Almacen') AND EXISTS(SELECT 1 FROM TransactionHistory t WHERE t.IdReceipt=d.IdReceipt AND t.IdProduct=d.IdProduct);
