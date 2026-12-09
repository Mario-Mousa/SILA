using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;

namespace SILA.Web.Models.ViewModels.Orders;

public class OrderIndexViewModel
{
    public IEnumerable<MaterialOrder> Orders { get; set; } = Enumerable.Empty<MaterialOrder>();
    public bool IsSupplier { get; set; }
    public MaterialOrderStatus? CurrentStatus { get; set; }

    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
    public int ConfirmedCount { get; set; }
    public int DispatchedCount { get; set; }
    public int DeliveredCount { get; set; }
    public int RejectedCount { get; set; }
    public int CancelledCount { get; set; }
}
