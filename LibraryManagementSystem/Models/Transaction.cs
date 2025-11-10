using LibraryManagementSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models;

public class Transaction
{
    public int TransactionId { get; set; }
    public int MemberId { get; set; }
    public string BookISBN { get; set; }
    public TransactionType Type { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal? Fine { get; set; }

    private static int _nextId = 1;

    public Transaction(int memberId, string bookISBN, TransactionType type)
    {
        TransactionId = _nextId++;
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