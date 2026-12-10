-- Existing ECommerceDB; EF migration creates Users. Do not store plaintext passwords.
USE ECommerceDB;
SELECT UserId, Name, Email, Role, IsActive, CASE WHEN LEN(PasswordHash)>0 THEN 'Stored' ELSE 'Missing' END AS HashStatus FROM dbo.Users;
SELECT i.name, i.is_unique FROM sys.indexes i WHERE i.object_id=OBJECT_ID('dbo.Users');
-- Sample Admin and Customer accounts are inserted using DevUserSeeder and ASP.NET Identity PasswordHasher.
