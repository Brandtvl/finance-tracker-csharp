using System;
using System.Linq;
using System.Collections.Generic;
using FinanceTracker.Models;

namespace FinanceTracker.Services
{
    public static class ReportService
    {
        public static double Balance(List<Transaction> data)
        {
            return data.Sum(t =>
                t.Type == "income" ? t.Amount : -t.Amount);
        }

        public static List<Transaction> ByDays(List<Transaction> data, int days)
        {
            DateTime from = DateTime.Now.AddDays(-days);
            return data.Where(t => t.Date >= from).ToList();
        }
    }
}
