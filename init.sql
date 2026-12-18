USE master;
GO

-- Existing dbo.Invoices and dbo.InvoiceItems tables and data are used directly.
SELECT InvoiceID, CustomerName FROM dbo.Invoices;
SELECT ItemID, InvoiceID, Name, Price FROM dbo.InvoiceItems;
