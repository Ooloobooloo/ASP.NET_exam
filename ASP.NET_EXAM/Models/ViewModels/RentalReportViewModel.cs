using System;
using System.Collections.Generic;

namespace ASP.NET_EXAM.Models.ViewModels
{
    public class RentalReportRow
    {
        public int No { get; set; }
        public string BookName { get; set; } = string.Empty;
        public DateTime RentalDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class RentalReportViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<RentalReportRow> Rows { get; set; } = new List<RentalReportRow>();
    }
}