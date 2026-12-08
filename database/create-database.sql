-- Optional: create only the empty database in SSMS; setup.ps1 can also create it through EF migrations.
IF DB_ID(N'ECommerceDB') IS NULL
    EXEC(N'CREATE DATABASE ECommerceDB');
GO
