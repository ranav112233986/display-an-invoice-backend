using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace InvoiceApi.Controllers;

[ApiController]
[Route("api/invoice")]
public class InvoiceController(IConfiguration configuration, ILogger<InvoiceController> logger) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInvoice(CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "DefaultConnection is not configured.");
        }

        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var invoiceCommand = connection.CreateCommand();
            invoiceCommand.CommandText = """
                SELECT TOP (1) InvoiceID, CustomerName
                FROM dbo.Invoices
                ORDER BY InvoiceID
                """;

            int invoiceId;
            string customerName;
            await using (var reader = await invoiceCommand.ExecuteReaderAsync(cancellationToken))
            {
                if (!await reader.ReadAsync(cancellationToken))
                {
                    return NotFound("No invoice found.");
                }

                invoiceId = reader.GetInt32(0);
                customerName = reader.GetString(1);
            }

            await using var itemsCommand = connection.CreateCommand();
            itemsCommand.CommandText = """
                SELECT Name, Price
                FROM dbo.InvoiceItems
                WHERE InvoiceID = @InvoiceID
                ORDER BY ItemID
                """;
            itemsCommand.Parameters.AddWithValue("@InvoiceID", invoiceId);

            var items = new List<object>();
            await using (var reader = await itemsCommand.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(new { name = reader.GetString(0), price = reader.GetDecimal(1) });
                }
            }

            return Ok(new { invoiceId, customerName, items });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to retrieve invoice from SQL Server.");
            return StatusCode(StatusCodes.Status500InternalServerError, "Unable to retrieve invoice.");
        }
    }
}
