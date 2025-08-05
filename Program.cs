using System.Security.Cryptography.X509Certificates;

namespace AdvancedC_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question1
            int[] numbers = { 7, 8, 9, 10, 1, 2, 3, 4, 5, 6 };

            Helper<int>.BubbleSort(numbers);

            foreach (var i in numbers) 
                Console.WriteLine(i);

            #endregion







        }
    }
}
