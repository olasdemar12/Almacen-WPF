.headers on
.mode column
PRAGMA user_version;
PRAGMA integrity_check;
PRAGMA foreign_key_check;
SELECT COUNT(*) AS Accounts FROM UserAccess;
SELECT COUNT(*) AS UnprotectedPasswords FROM UserAccess WHERE PasswordUser NOT LIKE 'PBKDF2-SHA256$600000$%';
SELECT COUNT(*) AS ConfiguredRecovery FROM AccountSecurity;
SELECT COUNT(*) AS UnprotectedAnswers FROM AccountSecurity WHERE AnswerHash NOT LIKE 'PBKDF2-SHA256$600000$%';
SELECT COUNT(*) AS MismatchedStock FROM AcademicStockReconciliation WHERE abs(Difference)>0.0000001;
