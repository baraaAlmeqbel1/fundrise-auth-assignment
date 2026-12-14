using System;
using System.Collections.Generic;
using System.Text;
namespace FundRise.Core.DTOs.AdminDashboard
{
    public class MonthlyRaisedDto
    {
        public int Year { get; set; }

        public int Month { get; set; }

        public decimal Amount { get; set; }
    }
}