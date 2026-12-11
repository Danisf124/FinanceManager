using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceManager.Models
{
    public class Transaction
    {
        public int Id {get; set;}
        public int WalletId {get; set;}
        public int CategoryId {get; set;}
        public decimal Amount {get; set;}
        public DateTime TransactionDate {get; set;}
    }
}