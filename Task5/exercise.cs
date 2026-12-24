using System;
using System.Collections.Generic;
using System.Text;

namespace les5
{
    public class exercise : IExercise
    {
        public void run()
        {
            Circle circle = new Circle();
            Rectangle rectangle = new Rectangle();
            circle.draw();
            rectangle.draw(); 
            var calculator2 = new Calculator.Calculator();
            Console.WriteLine($"Addition: {calculator2.Add(5, 3)}");
            Console.WriteLine($"Subtraction: {calculator2.Subtract(5, 3)}");
            Console.WriteLine($"Multiplication: {calculator2.Multiply(5, 3)}");
            Console.WriteLine($"Division: {calculator2.Divide(5, 3)}");
        }
    }
}
