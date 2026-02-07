namespace BubbleUp
{
    internal class Program
    {
        static void BubbleUP(int[] args)
        {
      
                int n = args.Length;
                bool swapped;

                for (int i = 0; i < n - 1; i++)
                {
                    swapped = false;

                    for (int a = 0; a < n - i - 1; a++)
                    {
                        if (args[a] > args[a + 1])
                        {
                            // swap
                            int temp = args[a];
                            args[a] = args[a + 1];
                            args[a + 1] = temp;

                            swapped = true;
                        }
                    }

                    // If no two elements were swapped, array is sorted
                    if (!swapped)
                        break;
                }
            }

            static void Main()
            {
                int[] numbers = { 5, 3, 8, 4, 2 };

                Console.WriteLine("Once:");
                Console.WriteLine(string.Join(", ", numbers));

                BubbleUP(numbers);

                Console.WriteLine("Sonra:");
                Console.WriteLine(string.Join(", ", numbers));
            }
        }

    }
