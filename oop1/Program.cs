using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop1
{
    internal class Program
    {
        #region Question 1
        /* a) What happens when a DeliveryAddress variable is copied into another variable
              and the copy is modified?
           Answer: DeliveryAddress is a struct (value type). Copying it creates an independent
           copy of the data, so modifying the copy does NOT change the original.

           b) What happens when a Customer variable is copied into another variable
              and one variable modifies the object?
           Answer: Customer is a class (reference type). Copying the variable copies only the
           reference, so both variables point to the SAME object. A modification made through
           one variable is visible through the other. */
        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
