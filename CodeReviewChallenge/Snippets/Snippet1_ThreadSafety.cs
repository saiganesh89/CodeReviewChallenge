using CodeReviewChallenge.Models;

namespace CodeReviewChallenge.Snippets;

// ============================================================================
// SNIPPET 1: Multi-Threaded Order Processing
// ============================================================================
// Context: This service processes incoming orders in parallel and tracks
// a running daily total. The team reports that order totals are sometimes
// incorrect in production and the application occasionally throws exceptions
// during peak load.
//
// Task: Identify ALL thread-safety issues, performance concerns, and bugs.
// ============================================================================

public class OrderProcessor
{
    private static decimal _dailyTotal = 0;
    private static List<string> _processedOrderIds = new List<string>();

    public async Task ProcessOrdersAsync(List<Order> orders)
    {
        var tasks = new List<Task>();

        foreach (var order in orders)
        {
            tasks.Add(Task.Run(() =>
            {
                var amount = CalculateOrderTotal(order);
                _dailyTotal += amount;
                _processedOrderIds.Add(order.OrderId);

                if (_dailyTotal > 100000)
                {
                    SendAlertToManager(_dailyTotal);
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());

        Console.WriteLine($"Processed {_processedOrderIds.Count} orders. Total: {_dailyTotal:C}");
    }

    public decimal GetDailyTotal() => _dailyTotal;

    private decimal CalculateOrderTotal(Order order)
    {
        Thread.Sleep(100); // Simulates a database call
        return order.Items.Sum(i => i.Price * i.Quantity);
    }

    private void SendAlertToManager(decimal total)
    {
        // Sends email alert to manager
    }
}
