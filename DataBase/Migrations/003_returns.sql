PRAGMA foreign_keys=ON;
BEGIN IMMEDIATE;
CREATE TEMP TABLE _guard3(ok INTEGER CHECK(ok=1));
INSERT INTO _guard3 SELECT user_version=2 FROM pragma_user_version;
INSERT INTO _guard3 SELECT NOT EXISTS(SELECT 1 FROM pragma_foreign_key_check);
CREATE TABLE Incidents(
 IdIncident INTEGER PRIMARY KEY AUTOINCREMENT,
 Folio TEXT NOT NULL UNIQUE,
 IdProduct INTEGER NOT NULL REFERENCES Products(IdProduct),
 IdSupplier INTEGER NOT NULL REFERENCES Suppliers(IdSupplier),
 IdUserAccess INTEGER NOT NULL REFERENCES UserAccess(IdUserAccess),
 IdLot INTEGER, Origin TEXT NOT NULL CHECK(Origin IN ('Almacen','Piso')),
 LabelLot TEXT NOT NULL CHECK(length(trim(LabelLot))>0),
 ExpirationDate TEXT CHECK(ExpirationDate IS NULL OR (length(ExpirationDate)=10 AND date(ExpirationDate,'+0 days') IS NOT NULL AND date(ExpirationDate,'+0 days')=ExpirationDate)),
 Reason TEXT NOT NULL CHECK(length(trim(Reason))>0), Quantity REAL NOT NULL CHECK(Quantity>0),
 RegisterDate TEXT NOT NULL, Notes TEXT NOT NULL DEFAULT '',
 CHECK((Origin='Almacen' AND IdLot IS NOT NULL) OR (Origin='Piso' AND IdLot IS NULL)),
 FOREIGN KEY(IdLot,IdProduct) REFERENCES Lots(IdLot,IdProduct)
);
CREATE TABLE SupplierReturns(
 IdReturn INTEGER PRIMARY KEY AUTOINCREMENT, Folio TEXT NOT NULL UNIQUE,
 IdIncident INTEGER NOT NULL UNIQUE REFERENCES Incidents(IdIncident),
 IdUserAccess INTEGER NOT NULL REFERENCES UserAccess(IdUserAccess),
 RegisterDate TEXT NOT NULL, State TEXT NOT NULL DEFAULT 'Pendiente' CHECK(State IN ('Pendiente','Enviada','Repuesta','Rechazada')),
 ExitDetailId INTEGER UNIQUE REFERENCES MovementDetails(IdMovementDetail), Notes TEXT NOT NULL DEFAULT ''
);
CREATE TABLE ReturnEvents(
 IdEvent INTEGER PRIMARY KEY AUTOINCREMENT, IdReturn INTEGER NOT NULL REFERENCES SupplierReturns(IdReturn),
 IdUserAccess INTEGER NOT NULL REFERENCES UserAccess(IdUserAccess), RegisterDate TEXT NOT NULL, State TEXT NOT NULL CHECK(State IN ('Pendiente','Enviada','Repuesta','Rechazada')), Notes TEXT NOT NULL DEFAULT ''
);
CREATE TABLE ReturnReplacements(
 IdReplacement INTEGER PRIMARY KEY AUTOINCREMENT, IdReturn INTEGER NOT NULL REFERENCES SupplierReturns(IdReturn),
 IdMovement INTEGER NOT NULL UNIQUE REFERENCES TransactionHistory(IdMovement), Quantity REAL NOT NULL CHECK(Quantity>0)
);
CREATE TABLE ReturnEvidence(
 IdEvidence INTEGER PRIMARY KEY AUTOINCREMENT, IdIncident INTEGER REFERENCES Incidents(IdIncident), IdReturn INTEGER REFERENCES SupplierReturns(IdReturn),
 FileName TEXT NOT NULL, MediaType TEXT NOT NULL CHECK(MediaType IN ('image/png','image/jpeg')), Content BLOB NOT NULL CHECK(typeof(Content)='blob' AND length(Content) BETWEEN 1 AND 10485760),
 IdUserAccess INTEGER NOT NULL REFERENCES UserAccess(IdUserAccess), RegisterDate TEXT NOT NULL,
 CHECK((IdIncident IS NULL)<>(IdReturn IS NULL))
);
CREATE VIEW AcademicReturns AS SELECT r.IdReturn,r.Folio,i.IdIncident,i.IdProduct,p.ProductName AS Producto,s.SupplierName AS Proveedor,i.Origin AS Origen,i.LabelLot AS Lote,i.Quantity AS Cantidad,i.Reason AS Motivo,r.RegisterDate AS Fecha,r.State AS Estado,COALESCE((SELECT SUM(z.Quantity) FROM ReturnReplacements z WHERE z.IdReturn=r.IdReturn),0) AS Repuesto,r.Notes AS Observaciones,t.Folio AS FolioSalida,i.Folio AS FolioIncidencia
FROM SupplierReturns r JOIN Incidents i ON i.IdIncident=r.IdIncident JOIN Products p ON p.IdProduct=i.IdProduct JOIN Suppliers s ON s.IdSupplier=i.IdSupplier LEFT JOIN MovementDetails d ON d.IdMovementDetail=r.ExitDetailId LEFT JOIN TransactionHistory t ON t.IdMovement=d.IdMovement;
CREATE VIEW AcademicExpiredIncidents AS SELECT i.IdIncident,i.Folio,i.RegisterDate AS Fecha,p.ProductName AS Producto,i.LabelLot AS Lote,i.Quantity AS Cantidad,s.SupplierName AS Proveedor,i.Origin AS Origen,i.ExpirationDate AS Caducidad,i.Notes AS Observaciones FROM Incidents i JOIN Products p ON p.IdProduct=i.IdProduct JOIN Suppliers s ON s.IdSupplier=i.IdSupplier WHERE i.Reason='Caducidad';
INSERT INTO _guard3 SELECT NOT EXISTS(SELECT 1 FROM pragma_foreign_key_check);
DROP TABLE _guard3;
PRAGMA user_version=3;
COMMIT;
