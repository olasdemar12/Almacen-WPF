.headers on
.mode column
PRAGMA integrity_check;
PRAGMA foreign_key_check;
SELECT COUNT(*) AS MismatchedStock FROM AcademicStockReconciliation WHERE abs(Difference)>0.0000001;
SELECT ProductName,TypeSale,TotalQuantity,MiniumStock,LotCount FROM AcademicStockSummary ORDER BY ProductName;
SELECT TypeMovement,COUNT(*) AS ConfirmedOperations FROM TransactionHistory WHERE Confirmed=1 GROUP BY TypeMovement;
SELECT COUNT(*) AS DirectFloorLines FROM ReceiptDetails WHERE Destination='Piso';
SELECT p.ProductName,l.LotCode,l.Quantity,l.ExpirationDate FROM Lots l JOIN Products p USING(IdProduct)
WHERE l.Quantity>0 AND l.ExpirationDate BETWEEN date('now','localtime') AND date('now','localtime','+7 days') ORDER BY l.ExpirationDate;
