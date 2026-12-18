# Invoice API

Open the solution/project in Visual Studio and run `InvoiceApi`.

- Swagger: `http://localhost:5080/swagger`
- Invoice endpoint: `http://localhost:5080/api/invoice`
- SQL Server configuration: update `appsettings.json` if needed. The provided SQL Server Express name may differ by machine.
- The API connects directly to the existing `master.dbo.Invoices` and `master.dbo.InvoiceItems` tables.
- `init.sql` is a read-only verification script for those existing tables.
