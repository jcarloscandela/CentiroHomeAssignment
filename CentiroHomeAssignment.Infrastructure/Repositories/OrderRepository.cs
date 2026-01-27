using CentiroHomeAssignment.Domain.Entities;
using CentiroHomeAssignment.Domain.Interfaces;
using CentiroHomeAssignment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.OrderLines)
                .OrderBy(o => o.OrderNumber)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByNumberAsync(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                return null;

            return await _context.Orders
                .Include(o => o.OrderLines)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
        }

        public async Task<bool> AddOrderAsync(Order order)
        {
            if (order == null)
                return false;

            try
            {
                var exists = await _context.Orders
                    .AnyAsync(o => o.OrderNumber == order.OrderNumber);

                if (exists)
                    return false;

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateOrderAsync(Order order)
        {
            if (order == null || string.IsNullOrWhiteSpace(order.OrderNumber))
                return false;

            try
            {
                var existingOrder = await _context.Orders
                    .Include(o => o.OrderLines)
                    .FirstOrDefaultAsync(o => o.OrderNumber == order.OrderNumber);

                if (existingOrder == null)
                    return false;

                existingOrder.OrderDate = order.OrderDate;
                existingOrder.CustomerName = order.CustomerName;
                existingOrder.CustomerNumber = order.CustomerNumber;

                _context.OrderLines.RemoveRange(existingOrder.OrderLines);

                foreach (var orderLine in order.OrderLines)
                {
                    orderLine.OrderId = existingOrder.Id;
                    orderLine.Order = existingOrder;
                    _context.OrderLines.Add(orderLine);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteOrderAsync(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                return false;

            try
            {
                var order = await _context.Orders
                    .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

                if (order == null)
                    return false;

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
