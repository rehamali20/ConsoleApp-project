using ConsoleApp_project;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp_project 
{
    class ShoppingCart : IPurchasable
    {
        private List<OrderItem> items = new List<OrderItem>();

        public void AddToCart(Product product, int quantity)
        {
            if (quantity > product.Stock)
            {
                throw new InsufficientStockException("Requested quantity is not available in stock");
            }

            var existingItem = items.FirstOrDefault(i => i.ProductId == product.Id);
            if (existingItem.ProductId != 0)
            {
                items.Remove(existingItem);
                quantity += existingItem.Quantity;
            }

            items.Add(new OrderItem(product.Id, product.Name, quantity, product.Price));
        }

        public void RemoveFromCart(int productId)
        {
            items.RemoveAll(i => i.ProductId == productId);
        }

        public List<OrderItem> GetItems()
        {
            return new List<OrderItem>(items);
        }

        public void Clear()
        {
            items.Clear();
        }
    }
}