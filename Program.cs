namespace Task_Day_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            char choice;

            do
            {

                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - Find a number");
                Console.WriteLine("C - Clear the list");
                Console.WriteLine("Q - Quit");
                Console.Write("Enter your choice: ");

                choice = Convert.ToChar(Console.ReadLine().ToUpper());

                switch (choice)
                {
                    case 'P':

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.Write("[ ");

                            for (int i = 0; i < numbers.Count; i++)
                            {
                                Console.Write(numbers[i] + " ");
                            }

                            Console.WriteLine("]");
                        }

                        break;

                    case 'A':

                        Console.Write("Enter a number: ");
                        int num = Convert.ToInt32(Console.ReadLine());

                        bool exists = false;

                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] == num)
                            {
                                exists = true;
                                break;
                            }
                        }

                        if (exists)
                        {
                            Console.WriteLine("Number already exists");
                        }
                        else
                        {
                            numbers.Add(num);
                            Console.WriteLine(num + " added");
                        }

                        break;

                    case 'M':

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            int sum = 0;

                            for (int i = 0; i < numbers.Count; i++)
                            {
                                sum += numbers[i];
                            }

                            double mean = (double)sum / numbers.Count;

                            Console.WriteLine("The mean is " + mean);
                        }

                        break;

                    case 'S':

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            int smallest = numbers[0];

                            for (int i = 1; i < numbers.Count; i++)
                            {
                                if (numbers[i] < smallest)
                                {
                                    smallest = numbers[i];
                                }
                            }

                            Console.WriteLine("The smallest number is " + smallest);
                        }

                        break;

                    case 'L':

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int largest = numbers[0];

                            for (int i = 1; i < numbers.Count; i++)
                            {
                                if (numbers[i] > largest)
                                {
                                    largest = numbers[i];
                                }
                            }

                            Console.WriteLine("The largest number is " + largest);
                        }

                        break;

                    case 'F':

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("The list is empty");
                        }
                        else
                        {
                            Console.Write("Enter number to search: ");
                            int search = Convert.ToInt32(Console.ReadLine());

                            bool found = false;

                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] == search)
                                {
                                    Console.WriteLine(search + " found at index " + i);
                                    found = true;
                                    break;
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine(search + " was not found");
                            }
                        }

                        break;

                    case 'C':

                        numbers.Clear();

                        Console.WriteLine("List cleared");

                        break;

                    case 'Q':

                        Console.WriteLine("Goodbye");
                        break;

                    default:

                        Console.WriteLine("Unknown selection, please try again");
                        break;
                }

            } while (choice != 'Q');
        }
    }
}
