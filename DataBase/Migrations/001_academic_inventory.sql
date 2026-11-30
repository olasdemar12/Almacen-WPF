-- Stock Master | Migración académica 001
-- Ejecutar una sola vez, sobre una COPIA de StockMaster.db con la aplicación cerrada.
-- Requiere user_version=0 y las tablas originales de develop.
-- En sqlite3 CLI usar .bail on antes de .read para detenerse ante cualquier error.
PRAGMA foreign_keys = ON;
BEGIN IMMEDIATE;
CREATE TEMP TABLE _sm_migration_guard (Ok INTEGER NOT NULL CHECK (Ok = 1));
INSERT INTO _sm_migration_guard SELECT user_version = 0 FROM pragma_user_version;
INSERT INTO _sm_migration_guard SELECT NOT EXISTS (SELECT 1 FROM pragma_foreign_key_check);

-- NULL significa que aún no se ha determinado si el producto controla caducidad.
ALTER TABLE Products ADD COLUMN RequiresExpiration INTEGER CHECK (RequiresExpiration IN (0,1));

CREATE TABLE Suppliers (
    IdSupplier INTEGER PRIMARY KEY AUTOINCREMENT,
    SupplierName TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK (length(trim(SupplierName)) > 0),
    ContactName TEXT,
    Phone TEXT,
    Notes TEXT,
    Active INTEGER NOT NULL DEFAULT 1 CHECK (Active IN (0,1))
);
CREATE TABLE ProductSuppliers (
    IdProduct INTEGER NOT NULL REFERENCES Products(IdProduct),
    IdSupplier INTEGER NOT NULL REFERENCES Suppliers(IdSupplier),
    PRIMARY KEY (IdProduct, IdSupplier)
);
CREATE INDEX IX_ProductSuppliers_Supplier ON ProductSuppliers(IdSupplier);

CREATE TABLE Lots (
    IdLot INTEGER PRIMARY KEY AUTOINCREMENT,
    IdProduct INTEGER NOT NULL REFERENCES Products(IdProduct),
    LotCode TEXT NOT NULL COLLATE NOCASE CHECK (length(trim(LotCode)) > 0),
    ExpirationDate TEXT CHECK (ExpirationDate IS NULL OR (length(ExpirationDate)=10 AND date(ExpirationDate,'+0 days') IS NOT NULL AND date(ExpirationDate,'+0 days')=ExpirationDate)),
    ReceivedDate TEXT CHECK (ReceivedDate IS NULL OR (length(ReceivedDate)=10 AND date(ReceivedDate,'+0 days') IS NOT NULL AND date(ReceivedDate,'+0 days')=ReceivedDate)),
    Quantity REAL NOT NULL DEFAULT 0 CHECK (typeof(Quantity) IN ('integer','real') AND Quantity >= 0),
    OpeningQuantity REAL NOT NULL DEFAULT 0 CHECK (typeof(OpeningQuantity) IN ('integer','real') AND OpeningQuantity >= 0),
    IsLegacy INTEGER NOT NULL DEFAULT 0 CHECK (IsLegacy IN (0,1)),
    Notes TEXT,
    UNIQUE (IdProduct, LotCode),
    UNIQUE (IdLot, IdProduct)
);
CREATE INDEX IX_Lots_Product_Expiry ON Lots(IdProduct, ExpirationDate);

CREATE TABLE Orders (
    IdOrder INTEGER PRIMARY KEY AUTOINCREMENT,
    Folio TEXT NOT NULL UNIQUE CHECK (length(trim(Folio)) > 0),
    IdSupplier INTEGER NOT NULL REFERENCES Suppliers(IdSupplier),
    IdUserAccess INTEGER NOT NULL REFERENCES UserAccess(IdUserAccess),
    RegisterDate TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    Notes TEXT,
    UNIQUE(IdOrder, IdSupplier)
);
CREATE TABLE OrderDetails (
    IdOrderDetail INTEGER PRIMARY KEY AUTOINCREMENT,
    IdOrder INTEGER NOT NULL REFERENCES Orders(IdOrder),
    IdProduct INTEGER NOT NULL REFERENCES Products(IdProduct),
    Destination TEXT NOT NULL CHECK (Destination IN ('Almacen','Piso')),
    Quantity REAL NOT NULL CHECK (typeof(Quantity) IN ('integer','real') AND Quantity > 0),
    UNIQUE(IdOrder,IdProduct,Destination),
    UNIQUE(IdOrderDetail,IdOrder,IdProduct,Destination)
);
CREATE TABLE Receipts (
    IdReceipt INTEGER PRIMARY KEY AUTOINCREMENT,
    Folio TEXT NOT NULL UNIQUE CHECK (length(trim(Folio)) > 0),
    IdSupplier INTEGER NOT NULL REFERENCES Suppliers(IdSupplier),
    IdOrder INTEGER,
    IdUserAccess INTEGER NOT NULL REFERENCES UserAccess(IdUserAccess),
    RegisterDate TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    Notes TEXT,
    FOREIGN KEY(IdOrder,IdSupplier) REFERENCES Orders(IdOrder,IdSupplier),
    UNIQUE(IdReceipt,IdOrder)
);
CREATE TABLE ReceiptDetails (
    IdReceiptDetail INTEGER PRIMARY KEY AUTOINCREMENT,
    IdReceipt INTEGER NOT NULL REFERENCES Receipts(IdReceipt),
    IdOrder INTEGER,
    IdOrderDetail INTEGER,
    IdProduct INTEGER NOT NULL REFERENCES Products(IdProduct),
    IdLot INTEGER,
    Destination TEXT NOT NULL CHECK (Destination IN ('Almacen','Piso')),
    Quantity REAL NOT NULL CHECK (typeof(Quantity) IN ('integer','real') AND Quantity > 0),
    Notes TEXT,
    CHECK ((Destination='Almacen' AND IdLot IS NOT NULL) OR (Destination='Piso' AND IdLot IS NULL)),
    CHECK ((IdOrder IS NULL) = (IdOrderDetail IS NULL)),
    FOREIGN KEY(IdLot,IdProduct) REFERENCES Lots(IdLot,IdProduct),
    FOREIGN KEY(IdReceipt,IdOrder) REFERENCES Receipts(IdReceipt,IdOrder),
    FOREIGN KEY(IdOrderDetail,IdOrder,IdProduct,Destination) REFERENCES OrderDetails(IdOrderDetail,IdOrder,IdProduct,Destination)
);
CREATE INDEX IX_ReceiptDetails_Order ON ReceiptDetails(IdOrderDetail);
CREATE INDEX IX_ReceiptDetails_Receipt ON ReceiptDetails(IdReceipt);
-- Evita omitir la vinculación de pedido cuando la cabecera sí tiene uno.
CREATE TRIGGER TR_ReceiptDetails_Order_Insert BEFORE INSERT ON ReceiptDetails
WHEN NEW.IdOrder IS NOT (SELECT IdOrder FROM Receipts WHERE IdReceipt=NEW.IdReceipt)
BEGIN SELECT RAISE(ABORT,'El pedido del detalle no coincide con la recepcion'); END;
CREATE TRIGGER TR_ReceiptDetails_Order_Update BEFORE UPDATE ON ReceiptDetails
WHEN NEW.IdOrder IS NOT (SELECT IdOrder FROM Receipts WHERE IdReceipt=NEW.IdReceipt)
BEGIN SELECT RAISE(ABORT,'El pedido del detalle no coincide con la recepcion'); END;

-- Ampliación compatible con el historial existente (no se atribuye usuario o lote desconocido).
ALTER TABLE TransactionHistory ADD COLUMN Folio TEXT;
ALTER TABLE TransactionHistory ADD COLUMN IdUserAccess INTEGER REFERENCES UserAccess(IdUserAccess);
ALTER TABLE TransactionHistory ADD COLUMN Reason TEXT;
ALTER TABLE TransactionHistory ADD COLUMN IdSupplier INTEGER REFERENCES Suppliers(IdSupplier);
ALTER TABLE TransactionHistory ADD COLUMN IdReceipt INTEGER REFERENCES Receipts(IdReceipt);
CREATE UNIQUE INDEX UX_TransactionHistory_Folio ON TransactionHistory(Folio) WHERE Folio IS NOT NULL;
UPDATE TransactionHistory SET Folio='LEG-' || printf('%08d',IdMovement) WHERE Folio IS NULL;

CREATE TABLE MovementDetails (
    IdMovementDetail INTEGER PRIMARY KEY AUTOINCREMENT,
    IdMovement INTEGER NOT NULL REFERENCES TransactionHistory(IdMovement),
    IdLot INTEGER NOT NULL REFERENCES Lots(IdLot),
    QuantityChange REAL NOT NULL CHECK (typeof(QuantityChange) IN ('integer','real') AND QuantityChange <> 0),
    QuantityBefore REAL NOT NULL CHECK (typeof(QuantityBefore) IN ('integer','real') AND QuantityBefore >= 0),
    QuantityAfter REAL NOT NULL CHECK (typeof(QuantityAfter) IN ('integer','real') AND QuantityAfter >= 0),
    CHECK (abs(QuantityBefore + QuantityChange - QuantityAfter) < 0.0000001),
    UNIQUE(IdMovement,IdLot)
);
CREATE INDEX IX_MovementDetails_Lot ON MovementDetails(IdLot,IdMovement);
CREATE TRIGGER TR_MovementDetails_Product_Insert BEFORE INSERT ON MovementDetails
WHEN (SELECT IdProduct FROM Lots WHERE IdLot=NEW.IdLot) IS NOT (SELECT IdProduct FROM TransactionHistory WHERE IdMovement=NEW.IdMovement)
BEGIN SELECT RAISE(ABORT,'El lote no pertenece al producto del movimiento'); END;
CREATE TRIGGER TR_MovementDetails_Product_Update BEFORE UPDATE ON MovementDetails
WHEN (SELECT IdProduct FROM Lots WHERE IdLot=NEW.IdLot) IS NOT (SELECT IdProduct FROM TransactionHistory WHERE IdMovement=NEW.IdMovement)
BEGIN SELECT RAISE(ABORT,'El lote no pertenece al producto del movimiento'); END;

CREATE TABLE Counts (
    IdCount INTEGER PRIMARY KEY AUTOINCREMENT,
    IdUserAccess INTEGER NOT NULL REFERENCES UserAccess(IdUserAccess),
    RegisterDate TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    Notes TEXT
);
CREATE TABLE CountDetails (
    IdCountDetail INTEGER PRIMARY KEY AUTOINCREMENT,
    IdCount INTEGER NOT NULL REFERENCES Counts(IdCount),
    IdLot INTEGER NOT NULL REFERENCES Lots(IdLot),
    SystemQuantity REAL NOT NULL CHECK (typeof(SystemQuantity) IN ('integer','real') AND SystemQuantity>=0),
    PhysicalQuantity REAL NOT NULL CHECK (typeof(PhysicalQuantity) IN ('integer','real') AND PhysicalQuantity>=0),
    LastMovementDetailId INTEGER REFERENCES MovementDetails(IdMovementDetail),
    AdjustmentMovementId INTEGER UNIQUE REFERENCES TransactionHistory(IdMovement),
    Reason TEXT,
    UNIQUE(IdCount,IdLot)
);

-- Una apertura identificada por producto conserva el saldo heredado sin inventar
-- una fecha, un proveedor, un lote físico ni un usuario de movimientos anteriores.
INSERT INTO Lots (IdProduct,LotCode,Quantity,OpeningQuantity,IsLegacy,Notes)
SELECT IdProduct,'MIGRADO-' || IdProduct,TotalAmount,TotalAmount,1,
       'Saldo de apertura heredado; lote fisico y caducidad pendientes de verificar.'
FROM CurrentStocks WHERE TotalAmount>0;

-- Consultas de control y agregación; CurrentStocks continúa como caché de compatibilidad.
CREATE VIEW AcademicStockSummary AS
SELECT p.IdProduct,p.ProductName,p.TypeSale,p.Active,
       COALESCE(l.TotalQuantity,0) AS TotalQuantity,
       s.MiniumStock,
       COALESCE(l.LotCount,0) AS LotCount
FROM Products p
LEFT JOIN (SELECT IdProduct,SUM(Quantity) AS TotalQuantity,COUNT(*) AS LotCount FROM Lots GROUP BY IdProduct) l ON l.IdProduct=p.IdProduct
LEFT JOIN CurrentStocks s ON s.IdProduct=p.IdProduct;
CREATE VIEW AcademicStockReconciliation AS
SELECT a.IdProduct,a.ProductName,a.TotalQuantity AS LotsQuantity,
       COALESCE(s.TotalAmount,0) AS LegacyQuantity,
       a.TotalQuantity-COALESCE(s.TotalAmount,0) AS Difference
FROM AcademicStockSummary a LEFT JOIN CurrentStocks s ON s.IdProduct=a.IdProduct;
CREATE VIEW AcademicOrderProgress AS
SELECT d.IdOrderDetail,d.IdOrder,d.IdProduct,d.Destination,d.Quantity AS OrderedQuantity,
       COALESCE(r.ReceivedQuantity,0) AS ReceivedQuantity,
       d.Quantity-COALESCE(r.ReceivedQuantity,0) AS PendingQuantity
FROM OrderDetails d LEFT JOIN (SELECT IdOrderDetail,SUM(Quantity) AS ReceivedQuantity FROM ReceiptDetails GROUP BY IdOrderDetail) r ON r.IdOrderDetail=d.IdOrderDetail;

INSERT INTO _sm_migration_guard SELECT NOT EXISTS (SELECT 1 FROM AcademicStockReconciliation WHERE abs(Difference)>0.0000001);
INSERT INTO _sm_migration_guard SELECT NOT EXISTS (SELECT 1 FROM pragma_foreign_key_check);
DROP TABLE _sm_migration_guard;
PRAGMA user_version = 1;
COMMIT;
