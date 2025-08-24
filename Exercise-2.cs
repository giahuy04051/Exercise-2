using System;
using System.Net.Http.Headers;
class Program
{
    static void Main(string[] args)
    {
        Ex_02e();
    }

    static void Ex_01a()
    {
        Console.Write("Type a Celsius temperature: ");
        string input = Console.ReadLine();
        if (double.TryParse(input, out double celsius))
        {
            //kelvin = celsius + 273 ,fahrenheit = celsius x 18 / 10 + 32
            double kelvin = celsius + 273;
            double fahrenheit = celsius * 18 / 10 + 32;

            Console.WriteLine($"Kelvin = {kelvin}");
            Console.WriteLine($"Fahrenheit = {fahrenheit}");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }

    static void Ex_01b()
    {
        Console.Write("Type a radius of a sphere: ");
        //surface = 4 * pi * radius squared, volume = 4 / 3 * pi * radius cubed//
        string input = Console.ReadLine();
        if (double.TryParse(input,out double radius))
        {
            double surface = 4 * Math.PI * Math.Pow(radius, 2);
            double volume = 4 / 3 * Math.PI * Math.Pow(radius, 3);
            Console.WriteLine($"Surface: {surface}");
            Console.WriteLine($"Volume: {volume}");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Please type a valid radius value");
            Console.ReadKey();
        }

    }

    static void Ex_01c()
    {
        Console.Write("Type number a: ");
        string inputA = Console.ReadLine();
        Console.Write("Type number b: ");
        string inputB = Console.ReadLine();
        if (double.TryParse(inputA, out double a) && double.TryParse(inputB, out double b))
        {
            double cong = a + b;
            double tru = a - b;
            double nhan = a * b;
            double du = a % b;
            Console.WriteLine($"{a} + {b} = {cong}");
            Console.WriteLine($"{a} - {b} = {tru}");
            Console.WriteLine($"{a} * {b} = {nhan}");
            Console.WriteLine($"{a} mod {b} = {du}");
            if (b != 0)
            {
                double chia = a / b;
                Console.WriteLine($"{a} / {b} = {chia}");
            }
            else
            {
                Console.WriteLine("Cannot divide by zero.");
            }

            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter valid numbers.");
            Console.ReadKey();
        }
    }

    static void Ex_02a()
    {
        Console.Write("Type number a: ");
        string inputA = Console.ReadLine();
        Console.Write("Type number b: ");
        string inputB = Console.ReadLine();
        if (double .TryParse(inputA, out double a) && double.TryParse(inputB, out double b))
        {
            Console.Write("Chose an operator (+, -, *, /, %): ");
            string op = Console.ReadLine();
            if (char .TryParse(op,out char dau))
            {
                switch (dau)
                {
                    case '+':
                        Console.WriteLine($"{a} + {b} = {a + b}");
                        break;
                    
                    case '-':
                        Console.WriteLine($"{a} - {b} = {a - b}");
                        break;

                    case '*':
                        Console.WriteLine($"{a} * {b} = {a * b}");
                        break;

                    case '/':
                        if (b != 0)
                        {
                            Console.WriteLine($"{a} / {b} = {a / b}");
                        }
                        else
                        {
                            Console.WriteLine("Cannot divide by zero.");
                        }
                        break;

                    case '%':
                        if (b != 0)
                        {
                            Console.WriteLine($"{a} mod {b} = {a % b}");
                        }
                        else
                        {
                            Console.WriteLine("Cannot divide by zero.");
                        }
                        break;                    
                }
            }
            else
            {
                Console.WriteLine("Invalid operator. Please enter one of +, -, *, /, %.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter valid numbers.");
            Console.ReadKey();
        }
    }

    static void Ex_02b()
    {
        //x= y^2 + 2y + 1
        int x;
        Console.Write("Type integer number from -5 to +5: ");
        string inputB = Console.ReadLine();
        if (int.TryParse(inputB, out int y) && y >= -5 && y <= 5)
        {
            if (y != 0)
            {
                //nhan thay delta = 0 suy ra pt co nghiem kep
                //nghiem kep x1 = x2 = -b/2a
                //x1=x2=-1
                Console.Write("The certain value of x = y2 + 2y + 1 is -1 ");
            }
            else
            {
                Console.WriteLine("The certain value of x = y2 + 2y + 1 is 1");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number between -5 and +5.");
            Console.ReadKey();
        }
    }

    static void Ex_02c()
    {
        Console.Write("Enter a distance (Ex: 100km): ");
        string inputDistance = Console.ReadLine();
        Console.Write("Enter time in hours (Ex: 2.5): ");
        string inputTime = Console.ReadLine();
        if (double.TryParse(inputDistance.Replace("km", ""), out double distance) && double.TryParse(inputTime, out double time) && time > 0)
        {
            double speed = distance / time;
            double miles = distance * 0.621371;
            Console.WriteLine($"Speed: {speed} km/h");
            Console.WriteLine($"Distance in miles: {miles} miles");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid distance and time.");
            Console.ReadKey();
        }

    }

    static void Ex_02d()
    {
        Console.Write("Enter a radius value of sphere: ");
        Console.ReadLine();
        string inputRadius = Console.ReadLine();
        if (double.TryParse(inputRadius, out double radius) && radius > 0)
        {
            double surface = 4 * Math.PI * Math.Pow(radius, 2);
            double volume = 4/3 * Math.PI * Math.Pow(radius, 3);
            Console.WriteLine($"Surface Area: {surface}");
            Console.WriteLine($"Volume: {volume}");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number for the radius.");
            Console.ReadKey();
        }
    }

    static void Ex_02e()
    {
        Console.Write("Enter a character: ");
        string inputChar = Console.ReadLine();
        if (char.TryParse(inputChar, out char character))
        {
            switch (character)
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                case 'A':
                case 'E':
                case 'I':
                case 'O':
                case 'U':
                    {
                        Console.WriteLine($"{character} is a vowel.");
                        Console.ReadKey();
                        break;
                    }
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                    {
                        Console.WriteLine($"{character} is a digit.");
                        Console.ReadKey();
                        break;
                    }
            }
            if (!char.IsLetterOrDigit(character))
            {
                Console.Write($"{character} is a symbol.");
                Console.ReadKey();
            }
            else
            {
                Console.Write($"{character} is a other");
                Console.ReadKey();
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a single character.");
        }

    }
    



}
