using LibraryAppWithADO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppWithADO.Models;

public class Transaction
{
    public Guid TransactionId { get;} = Guid.NewGuid();
    public int MemberId { get; set; }
    public string BookISBN { get; set; }
    public TransactionType Type { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal? Fine { get; set; }

    public Transaction(int memberId, string bookISBN, TransactionType type)
    {
        MemberId = memberId;
        BookISBN = bookISBN;
        Type = type;
        TransactionDate = DateTime.Now;
    }

    public override string ToString()
    {
        return $"Transaction ID: {TransactionId}\n" +
               $"Member: {MemberId}\n" +
               $"Book: {BookISBN}\n" +
               $"Type: {Type}\n" +
               $"Date: {TransactionDate:yyyy-MM-dd}\n";
    }
}