using ConsoleApp_project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApp_project
{
    class Order : IPayable
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> Items { get; set; }
        public string PaymentMethod { get; set; }

        public Order(int id, string customerName)
        {
            Id = id;
            CustomerName = customerName;
            OrderDate = DateTime.Now;
            Items = new List<OrderItem>();
        }

        public decimal CalculateTotal()
        {
            return Items.Sum(item => item.Total);
        }

        public void ProcessPayment(string paymentMethod)
        {
            PaymentMethod = paymentMethod;
        }

        public string GenerateInvoice()
        {
            StringBuilder invoice = new StringBuilder();
            invoice.AppendLine("=================================");
            invoice.AppendLine("        SALES INVOICE");
            invoice.AppendLine("=================================");
            invoice.AppendLine($"Invoice Number: {Id}");
            invoice.AppendLine($"Customer Name: {CustomerName}");
            invoice.AppendLine($"Date: {OrderDate:yyyy-MM-dd HH:mm}");
            invoice.AppendLine("---------------------------------");
            invoice.AppendLine("Product\t\tQty\tPrice\tTotal");
            invoice.AppendLine("---------------------------------");

            foreach (var item in Items)
            {
                invoice.AppendLine($"{item.ProductName}\t{item.Quantity}\t{item.Price:F2}\t{item.Total:F2}");
            }

            invoice.AppendLine("---------------------------------");
            invoice.AppendLine($"Total: {CalculateTotal():F2}");
            invoice.AppendLine($"Payment Method: {PaymentMethod}");
            invoice.AppendLine("=================================");

            return invoice.ToString();
        }
    }
}