using System.Data;
using CodeReviewChallenge.Models;
using Microsoft.Data.SqlClient;

namespace CodeReviewChallenge.Snippets;

// ============================================================================
// SNIPPET 3: Stored Procedure Execution and Connection Handling
// ============================================================================
// Context: This service calls a stored procedure to import invoices in bulk.
// The DBA reports that the database connection pool is frequently exhausted
// and there are orphaned transactions in production.
//
// Task: Identify ALL resource leaks, SQL injection vulnerabilities,
//       transaction handling bugs, and performance issues.
// ============================================================================

public class InvoiceImportService
{
    private readonly string _connectionString;

    public InvoiceImportService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<ImportResult> ImportInvoicesAsync(List<InvoiceRecord> invoices)
    {
        var result = new ImportResult();
        var connection = new SqlConnection(_connectionString);
        connection.Open();

        foreach (var invoice in invoices)
        {
            var transaction = connection.BeginTransaction();

            try
            {
                var command = new SqlCommand("sp_ImportInvoice", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Transaction = transaction;

                command.Parameters.AddWithValue("@InvoiceNumber", invoice.InvoiceNumber);
                command.Parameters.AddWithValue("@VendorId", invoice.VendorId);
                command.Parameters.AddWithValue("@Amount", invoice.Amount);
                command.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate);
                command.Parameters.AddWithValue("@Description", invoice.Description ?? "");

                var returnValue = command.ExecuteScalar();
                result.SuccessCount++;

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Duplicate key
                {
                    result.DuplicateCount++;
                }
                else
                {
                    result.FailedCount++;
                    result.Errors.Add($"Invoice {invoice.InvoiceNumber}: {ex.Message}");
                }
            }
        }

        connection.Close();
        return result;
    }

    public DataTable GetImportHistory(DateTime startDate, DateTime endDate)
    {
        var dt = new DataTable();

        var connection = new SqlConnection(_connectionString);
        connection.Open();

        var command = new SqlCommand(
            $"SELECT * FROM ImportHistory WHERE ImportDate BETWEEN '{startDate}' AND '{endDate}'",
            connection);

        var reader = command.ExecuteReader();
        dt.Load(reader);

        return dt;
    }
}
