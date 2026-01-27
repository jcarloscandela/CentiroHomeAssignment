using CentiroHomeAssignment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CentiroHomeAssignment.Application.Validation
{
    /// <summary>
    /// Service for validating orders and order lines with detailed error reporting
    /// </summary>
    public interface IOrderValidator
    {
        /// <summary>
        /// Validates an order and returns validation result
        /// </summary>
        ValidationResult ValidateOrder(Order order);

        /// <summary>
        /// Validates an order line and returns validation result
        /// </summary>
        ValidationResult ValidateOrderLine(OrderLine orderLine, int lineNumber = 0);
    }

    /// <summary>
    /// Result of a validation operation
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid => !Errors.Any();
        public List<string> Errors { get; set; }

        public ValidationResult()
        {
            Errors = new List<string>();
        }

        public void AddError(string error)
        {
            Errors.Add(error);
        }

        public void AddErrors(IEnumerable<string> errors)
        {
            Errors.AddRange(errors);
        }
    }

    /// <summary>
    /// Default implementation of order validation logic
    /// </summary>
    public class OrderValidator : IOrderValidator
    {
        public ValidationResult ValidateOrder(Order order)
        {
            var result = new ValidationResult();

            if (order == null)
            {
                result.AddError("Order cannot be null");
                return result;
            }

            // Validate order fields
            if (string.IsNullOrWhiteSpace(order.OrderNumber))
                result.AddError("Order number is required");

            if (string.IsNullOrWhiteSpace(order.CustomerName))
                result.AddError("Customer name is required");

            if (string.IsNullOrWhiteSpace(order.CustomerNumber))
                result.AddError("Customer number is required");

            if (order.OrderDate == DateTime.MinValue)
                result.AddError("Order date is required");

            if (order.OrderDate > DateTime.Now.AddYears(1))
                result.AddError("Order date cannot be more than 1 year in the future");

            // Validate order lines
            if (order.OrderLines == null || !order.OrderLines.Any())
            {
                result.AddError("Order must have at least one order line");
            }
            else
            {
                int lineIndex = 1;
                foreach (var line in order.OrderLines)
                {
                    var lineResult = ValidateOrderLine(line, lineIndex);
                    result.AddErrors(lineResult.Errors);
                    lineIndex++;
                }
            }

            return result;
        }

        public ValidationResult ValidateOrderLine(OrderLine orderLine, int lineNumber = 0)
        {
            var result = new ValidationResult();
            var prefix = lineNumber > 0 ? $"Order line {lineNumber}: " : "";

            if (orderLine == null)
            {
                result.AddError($"{prefix}Order line cannot be null");
                return result;
            }

            if (string.IsNullOrWhiteSpace(orderLine.ProductNumber))
                result.AddError($"{prefix}Product number is required");

            if (string.IsNullOrWhiteSpace(orderLine.Name))
                result.AddError($"{prefix}Product name is required");

            if (orderLine.Quantity <= 0)
                result.AddError($"{prefix}Quantity must be greater than 0");

            if (orderLine.Quantity > 10000)
                result.AddError($"{prefix}Quantity cannot exceed 10,000");

            if (orderLine.Price < 0)
                result.AddError($"{prefix}Price cannot be negative");

            if (orderLine.Price > 1000000)
                result.AddError($"{prefix}Price cannot exceed 1,000,000");

            if (orderLine.OrderLineNumber <= 0)
                result.AddError($"{prefix}Order line number must be greater than 0");

            return result;
        }
    }
}
