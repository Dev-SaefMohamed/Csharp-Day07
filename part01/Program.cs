using System;

namespace Task7Solutions
{
    internal class Program
    {
        /// <summary>
        /// Represents a Car with basic properties and multiple constructors.
        /// </summary>
        public class Car
        {
            public int Id { get; set; }
            public string Brand { get; set; }
            public decimal Price { get; set; }

            // Default constructor: Initializes properties to default values.
            public Car()
            {
                Id = 0;
                Brand = "Unknown";
                Price = 0.0m;
                Console.WriteLine("  Car: Default constructor called.");
            }

            // Constructor with Id: Chains to default constructor.
            public Car(int id) : this()
            {
                Id = id;
                Console.WriteLine($"  Car: Constructor with Id ({id}) called.");
            }

            // Constructor with Id and Brand: Chains to Id constructor.
            public Car(int id, string brand) : this(id)
            {
                Brand = brand;
                Console.WriteLine($"  Car: Constructor with Id ({id}) and Brand ({brand}) called.");
            }

            // Constructor with all parameters: Chains to Id and Brand constructor.
            public Car(int id, string brand, decimal price) : this(id, brand)
            {
                Price = price;
                Console.WriteLine($"  Car: Constructor with all parameters ({id}, {brand}, {price:C}) called.");
            }

            /// <summary>
            /// Represents the car's movement.
            /// </summary>
            public void Move()
            {
                Console.WriteLine("  Car is moving!");
            }
        }

        /// <summary>
        /// Class for demonstrating method overloading.
        /// </summary>
        public class Calculator
        {
            /// <summary>
            /// Sums two integers.
            /// </summary>
            public int Sum(int a, int b)
            {
                Console.WriteLine($"  Calculator: Summing two integers ({a} + {b})");
                return a + b;
            }

            /// <summary>
            /// Sums three integers.
            /// </summary>
            public int Sum(int a, int b, int c)
            {
                Console.WriteLine($"  Calculator: Summing three integers ({a} + {b} + {c})");
                return a + b + c;
            }

            /// <summary>
            /// Sums two doubles.
            /// </summary>
            public double Sum(double a, double b)
            {
                Console.WriteLine($"  Calculator: Summing two doubles ({a} + {b})");
                return a + b;
            }
        }

        /// <summary>
        /// Base class for inheritance and method overriding.
        /// </summary>
        public class Parent
        {
            public int X { get; set; }
            public int Y { get; set; }

            public Parent(int x, int y)
            {
                X = x;
                Y = y;
                Console.WriteLine("  Parent: Base constructor called.");
            }

            /// <summary>
            /// Calculates the product of X and Y. Marked virtual to allow overriding.
            /// </summary>
            public virtual int Product()
            {
                Console.WriteLine("  Parent: Product() (virtual) called.");
                return X * Y;
            }

            /// <summary>
            /// Provides a string representation for Parent objects.
            /// </summary>
            public override string ToString()
            {
                return $"Parent(X:{X}, Y:{Y})";
            }
        }

        /// <summary>
        /// Derived class inheriting from Parent.
        /// </summary>
        public class Child : Parent
        {
            public int Z { get; set; }

            // Constructor chaining to the base class constructor.
            public Child(int x, int y, int z) : base(x, y)
            {
                Z = z;
                Console.WriteLine("  Child: Derived constructor called (chained to Parent).");
            }

            /// <summary>
            /// Hides the base class Product() method using the 'new' keyword.
            /// This creates a new method in Child, rather than replacing the base method polymorphically.
            /// </summary>
            public new int Product()
            {
                Console.WriteLine("  Child: Product() (new keyword) called.");
                return X * Y * Z;
            }

            /// <summary>
            /// Provides a string representation for Child objects.
            /// </summary>
            public override string ToString()
            {
                return $"Child(X:{X}, Y:{Y}, Z:{Z})";
            }
        }


        // --- Interface Definitions for Problems ---

        /// <summary>
        /// Interface for shapes, defining common properties and methods.
        /// </summary>
        public interface IShape
        {
            double Area { get; }
            void Draw();

            /// <summary>
            /// Default implementation for printing shape details.
            /// Introduced in C# 8.0 to allow interfaces to evolve without breaking changes.
            /// </summary>
            void PrintDetails()
            {
                Console.WriteLine($"  Shape Details: Area = {Area:F2}");
            }
        }

        /// <summary>
        /// Class Rectangle implementing IShape.
        /// </summary>
        public class Rectangle : IShape
        {
            public double Length { get; set; }
            public double Width { get; set; }

            public Rectangle(double length, double width)
            {
                Length = length;
                Width = width;
            }

            // Implements Area property from IShape.
            public double Area => Length * Width;

            // Implements Draw() method from IShape.
            public void Draw()
            {
                Console.WriteLine($"  Drawing a Rectangle with Length {Length} and Width {Width}.");
            }
        }

        /// <summary>
        /// Class Circle implementing IShape.
        /// </summary>
        public class Circle : IShape
        {
            public double Radius { get; set; }

            public Circle(double radius)
            {
                Radius = radius;
            }

            // Implements Area property from IShape.
            public double Area => Math.PI * Radius * Radius;

            // Implements Draw() method from IShape.
            public void Draw()
            {
                Console.WriteLine($"  Drawing a Circle with Radius {Radius}.");
            }
            // PrintDetails() is inherited from IShape's default implementation.
        }

        /// <summary>
        /// Interface for movable objects.
        /// </summary>
        public interface IMovable
        {
            void Move();
        }

        /// <summary>
        /// Interface for readable objects.
        /// </summary>
        public interface IReadable
        {
            void Read();
        }

        /// <summary>
        /// Interface for writable objects.
        /// </summary>
        public interface IWritable
        {
            void Write();
        }

        /// <summary>
        /// Class File implementing both IReadable and IWritable interfaces.
        /// </summary>
        public class File : IReadable, IWritable
        {
            private string content;

            public File(string initialContent)
            {
                content = initialContent;
            }

            public void Read()
            {
                Console.WriteLine($"  Reading file content: '{content}'");
            }

            public void Write()
            {
                Console.WriteLine("  Writing to file...");
            }
        }

        /// <summary>
        /// Base class for abstract/virtual method demonstration.
        /// </summary>
        public abstract class ShapeBase
        {
            // A virtual method with a default implementation.
            public virtual void Draw()
            {
                Console.WriteLine("  Drawing ShapeBase.");
            }

            // An abstract method with no implementation, must be implemented by derived classes.
            public abstract double CalculateArea();
        }

        /// <summary>
        /// Derived class implementing abstract/virtual methods from ShapeBase.
        /// </summary>
        public class RectangleDerived : ShapeBase
        {
            public double Length { get; set; }
            public double Width { get; set; }

            public RectangleDerived(double length, double width)
            {
                Length = length;
                Width = width;
            }

            // Overrides the virtual Draw() method.
            public override void Draw()
            {
                Console.WriteLine($"  Drawing a RectangleDerived with Length {Length} and Width {Width}.");
            }

            // Implements the abstract CalculateArea() method.
            public override double CalculateArea()
            {
                return Length * Width;
            }
        }


        static void Main(string[] args)
        {
            #region Problem 1: Class Car with Multiple Constructors

            /*
               Problem:
               O Define a class Car with properties Id, Brand, and Price.
               O Write multiple constructors:
                 1. Default constructor.
                 2. Constructor with one parameter (Id).
                 3. Constructor with two parameters (Id, Brand).
                 4. Constructor with all three parameters.
               O Demonstrate the constructors by creating objects.
            */

            Console.WriteLine("--- Problem 1: Class Car with Multiple Constructors ---");

            // Demonstrating various constructors
            Car car1 = new Car();
            Car car2 = new Car(1);
            Car car3 = new Car(2, "Toyota");
            Car car4 = new Car(3, "Honda", 25000.00m);

            Console.WriteLine($"  Car 1: Id={car1.Id}, Brand={car1.Brand}, Price={car1.Price:C}");
            Console.WriteLine($"  Car 2: Id={car2.Id}, Brand={car2.Brand}, Price={car2.Price:C}");
            Console.WriteLine($"  Car 3: Id={car3.Id}, Brand={car3.Brand}, Price={car3.Price:C}");
            Console.WriteLine($"  Car 4: Id={car4.Id}, Brand={car4.Brand}, Price={car4.Price:C}");
            Console.WriteLine();

            #endregion

            #region Problem 2: Class Calculator with Overloaded Sum Methods

            /*
               Problem:
               O Write a class Calculator with overloaded Sum() methods to:
                 1. Add two integers.
                 2. Add three integers.
                 3. Add two doubles.
               O Write a program to test each overload.
            */

            Console.WriteLine("--- Problem 2: Calculator with Overloaded Sum Methods ---");

            Calculator calc = new Calculator();

            // Testing each overloaded Sum method
            int sumInt1 = calc.Sum(10, 5);
            Console.WriteLine($"  Sum of 10 and 5 (integers): {sumInt1}");

            int sumInt2 = calc.Sum(10, 5, 20);
            Console.WriteLine($"  Sum of 10, 5, and 20 (integers): {sumInt2}");

            double sumDouble = calc.Sum(10.5, 2.3);
            Console.WriteLine($"  Sum of 10.5 and 2.3 (doubles): {sumDouble:F2}");

            Console.WriteLine();

            #endregion

            #region Problem 3: Constructor Chaining in Inheritance

            /*
               Problem:
               O Create a base class Parent with properties x and y, and a constructor to initialize them.
               O Create a derived class Child with an additional property z, and chain its constructor to the base class.
               O Demonstrate constructor chaining by creating an instance of Child.
            */

            Console.WriteLine("--- Problem 3: Constructor Chaining ---");

            // Creating a Child instance demonstrates constructor chaining,
            // as Child's constructor explicitly calls Parent's constructor using 'base()'.
            Child childInstance = new Child(10, 20, 30);

            Console.WriteLine($"  Child instance properties: X={childInstance.X}, Y={childInstance.Y}, Z={childInstance.Z}");
            Console.WriteLine();

            #endregion

            #region Problem 4: new vs. override in Method Overriding

            /*
               Problem:
               O Define a method Product() in the Parent class to return x*y
               O In the Child class:
                 1. Override the Product() method using the new keyword.
                 2. Override it using the override keyword.
               O Demonstrate the difference in behavior using an instance of Child.
            */

            Console.WriteLine("--- Problem 4: new vs. override in Method Overriding ---");

            Parent parentObj = new Parent(5, 4);
            Child childObj = new Child(5, 4, 2); // X=5, Y=4, Z=2

            Console.WriteLine($"  Parent object calling Product(): {parentObj.Product()}");

            Console.WriteLine("\n  Demonstrating 'new' keyword behavior:");
            // When accessed through Child reference, Child's 'new' Product() is called.
            Console.WriteLine($"  Child object calling Product(): {childObj.Product()}");

            // When accessed through a Parent reference holding a Child object,
            // the 'new' method in Child is hidden, and Parent's method is called.
            Parent parentRefToChild = new Child(5, 4, 2);
            Console.WriteLine($"  Parent reference to Child calling Product(): {parentRefToChild.Product()}");

            Console.WriteLine();

            #endregion

            #region Problem 5: Override ToString() in Parent and Child

            /*
               Problem:
               O Override the ToString() method in Parent to return (X,Y) and in Child to return (X, Y, Z).
               O Demonstrate polymorphism by printing instances of both Parent and Child.
            */

            Console.WriteLine("--- Problem 5: Override ToString() and Polymorphism ---");

            Parent baseInstance = new Parent(1, 2);
            Child derivedInstance = new Child(10, 20, 30);

            // Printing instances demonstrates polymorphism, as ToString() is overridden.
            Console.WriteLine($"  Base instance: {baseInstance}");
            Console.WriteLine($"  Derived instance: {derivedInstance}");

            // Polymorphic reference: Parent reference holds a Child object,
            // still calls Child's ToString() due to runtime polymorphism.
            Parent polymorphicRef = new Child(100, 200, 300);
            Console.WriteLine($"  Polymorphic reference (Parent ref to Child): {polymorphicRef}");

            Console.WriteLine();

            #endregion

            #region Problem 6: Interface IShape Implementation (Rectangle)

            /*
               Problem:
               O Define an interface IShape with:
                 1. A property Area (get-only).
                 2. A method Draw().
               O Create a class Rectangle implementing IShape with its own version of Draw() and Area.
               O Test the implementation.
            */

            Console.WriteLine("--- Problem 6: Interface IShape Implementation (Rectangle) ---");

            Rectangle rect = new Rectangle(5.0, 10.0);

            Console.WriteLine($"  Rectangle Area: {rect.Area:F2}");
            rect.Draw();

            // Demonstrating polymorphism with interfaces:
            IShape shapeRect = rect;
            Console.WriteLine($"  Area via IShape reference: {shapeRect.Area:F2}");
            shapeRect.Draw();

            Console.WriteLine();

            #endregion

            #region Problem 7: Interface with Default Implementation (IShape and Circle)

            /*
               Problem:
               O Modify the IShape interface to include a default implementation of a method PrintDetails().
               O Create a class Circle that implements IShape.
               O Call PrintDetails() on an instance of Circle.
            */

            Console.WriteLine("--- Problem 7: Interface with Default Implementation ---");

            Circle circle = new Circle(7.0);

            Console.WriteLine($"  Circle Area: {circle.Area:F2}");
            circle.Draw();
            // Call the default implementation from IShape directly via the instance.
            circle.PrintDetails();

            // Also accessible via an interface reference.
            IShape shapeCircle = circle;
            shapeCircle.PrintDetails();

            Console.WriteLine();

            #endregion

            #region Problem 8: Interface IMovable and Class Car

            /*
               Problem:
               O Define an interface IMovable with a method Move().
               O Create a class Car implementing IMovable.
               O Use an IMovable reference to access the Car object and call Move().
            */

            Console.WriteLine("--- Problem 8: Interface IMovable and Class Car ---");

            Car myCar = new Car(10, "Tesla", 60000m);

            // Using an IMovable reference to access the Car object and call Move().
            IMovable movableObject = myCar; // Upcasting Car to IMovable interface type

            Console.WriteLine($"  Accessing Car's Move method via IMovable reference:");
            movableObject.Move();

            Console.WriteLine();

            #endregion

            #region Problem 9: Multiple Interfaces (IReadable, IWritable, File)

            /*
               Problem:
               O Create two interfaces, IReadable and IWritable, each with a method (Read() and Write()).
               O Create a class File that implements both interfaces.
               O Demonstrate using the File class.
            */

            Console.WriteLine("--- Problem 9: Multiple Interfaces ---");

            File myFile = new File("This is some initial content.");

            // Demonstrating the File class through both interfaces.
            Console.WriteLine("  Using File class directly:");
            myFile.Read();
            myFile.Write();

            Console.WriteLine("\n  Accessing via IReadable interface reference:");
            IReadable readableFile = myFile;
            readableFile.Read();

            Console.WriteLine("\n  Accessing via IWritable interface reference:");
            IWritable writableFile = myFile;
            writableFile.Write();

            Console.WriteLine();

            #endregion

            #region Problem 10: Base Class Shape with Virtual and Abstract Methods

            /*
               Problem:
               O Create a base class Shape with:
                 1. A virtual method Draw() that prints "Drawing Shape".
                 2. An abstract method CalculateArea() for area calculation.
               O Create a derived class Rectangle overriding Draw() and implementing CalculateArea().
               O Demonstrate the usage with objects of Rectangle.
            */

            Console.WriteLine("--- Problem 10: Virtual and Abstract Methods ---");

            // Abstract classes cannot be instantiated directly.
            // ShapeBase myShape = new ShapeBase(); // This would be a compile-time error.

            RectangleDerived rectDerived = new RectangleDerived(6.0, 8.0);

            // Calling the overridden virtual method.
            rectDerived.Draw();

            // Calling the implemented abstract method.
            Console.WriteLine($"  Area of RectangleDerived: {rectDerived.CalculateArea():F2}");

            // Demonstrating polymorphism: A base class reference can hold a derived class object.
            ShapeBase polyShape = rectDerived;
            polyShape.Draw(); // Calls RectangleDerived's Draw() due to runtime polymorphism.
            Console.WriteLine($"  Area via ShapeBase reference: {polyShape.CalculateArea():F2}");

            Console.WriteLine();

            #endregion

        }
    }
}