using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApp_project
{
    interface IPayable
    {
        decimal CalculateTotal();
        void ProcessPayment(string paymentMethod);
    }

    interface IPurchasable
    {
        void AddToCart(Product product, int quantity);
        void RemoveFromCart(int productId);
    }
}