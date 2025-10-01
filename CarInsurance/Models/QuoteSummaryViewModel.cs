using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CarInsurance.Models
{
    public class QuoteSummaryViewModel
    {


        public int TotalQuotes { get; set; }
        public decimal AverageQuote { get; set; }
        public decimal HighestQuote { get; set; }
        public decimal LowestQuote { get; set; }





    }
}