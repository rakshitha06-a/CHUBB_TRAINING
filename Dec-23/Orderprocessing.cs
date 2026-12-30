using System;

// Custom Exception
class InsufficientStockException : Exception
{
    public InsufficientStockException(string message)
        : base(message)
    {
    }
}

class Product
{
    public int Stock { get; set; } = 20;
}

class Program
{
    static void Main()
    {
        Product product = new Product();

        try
        {
            Console.Write("Enter quantity to purchase: ");

            int quantity = int.Parse(Console.ReadLine()!);

            if (quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero"
                );
            }

            if (quantity > product.Stock)
            {
                throw new InsufficientStockException(
                    "Insufficient stock available"
                );
            }

            product.Stock -= quantity;

            Console.WriteLine("Order successful!");
            Console.WriteLine("Remaining stock: " + product.Stock);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid number");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (InsufficientStockException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Order processing completed");
        }
    }
}