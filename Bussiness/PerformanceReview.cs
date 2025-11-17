using System;
using System.Collections.Generic;

namespace DataAccess;

public partial class PerformanceReview
{
    public int ReviewId { get; set; }

    public string EmployeeId { get; set; } = null!;

    public DateOnly ReviewDate { get; set; }

    public string? Reviewer { get; set; }

    public int? Score { get; set; }

    public string? Comments { get; set; }

    public string? Result { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
