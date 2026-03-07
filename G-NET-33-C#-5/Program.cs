using G_NET_33_C__5.Enums;
using System.Threading.Tasks.Dataflow;

namespace G_NET_33_C__5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            #region Q1


            //bool isParsed;
            //Days days;
            //do
            //{
            //    Console.Write("Enter Number of the week from (1-7):");
            //    isParsed = Enum.TryParse(Console.ReadLine(), true, out days );
            //}

            //while (!isParsed|| !Enum.IsDefined(days));

            //switch (days)
            //{
            //    case Days.Saturday:
            //        Console.WriteLine($"Day is : {Days.Saturday}");
            //        Console.WriteLine("It 's Weekend Day ");
            //        break;
            //        case Days.Sunday:
            //        Console.WriteLine($"Day is : {Days.Sunday}");
            //        Console.WriteLine(" this is Workday");
            //        break;
            //        case Days.Monday:
            //        Console.WriteLine($"Day is : {Days.Monday}");
            //        Console.WriteLine("this is workday");
            //        break;
            //        case Days.Tuesday:
            //        Console.WriteLine($"Day is : {Days.Tuesday}");
            //        Console.WriteLine("this is workday");
            //        break;
            //        case Days.Wednesday:
            //        Console.WriteLine($"Day is : {Days.Wednesday}");
            //        Console.WriteLine("this is workday");
            //        break;
            //        case Days.Thursday:
            //        Console.WriteLine($"Day is : {Days.Thursday}");
            //        Console.WriteLine("this is workday");
            //        break;
            //        case Days.Friday
            //        :
            //        Console.WriteLine($"Day is : {Days.Friday}");
            //        Console.WriteLine("It 's Weekend Day ");
            //        break;

            //}


            #endregion
            #endregion
            #region Part 02
            #region  Q1
            //Console.Write("Please Enter Array size : ");
            //bool isParsed = int.TryParse(Console.ReadLine(), out int size);
            //int[] arr = new int[size];
            //int sum = 0;
            //double avg = 0;

            //int max = int.MinValue;
            //int min = int.MaxValue;

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    int num;
            //    do
            //    {
            //        Console.Write($"Enter Element [{i}] : ");
            //        isParsed = int.TryParse(Console.ReadLine(), out num);

            //    } while (!isParsed);

            //    arr[i] = num;

            //    sum += arr[i];

            //    if (arr[i] > max)
            //        max = arr[i];

            //    if (arr[i] < min)
            //        min = arr[i];
            //}

            //avg = (double)sum / arr.Length;

            //Console.WriteLine($"Sum = {sum}");
            //Console.WriteLine($"Average = {avg}");
            //Console.WriteLine($"Max = {max}");
            //Console.WriteLine($"Min = {min}");

            //Console.Write($" Reverse is  ");

            //for (int i = arr.Length-1; i>=0; i--)
            //{
            //    Console.Write($"  {arr[i]}, ");
            //}



            #endregion
            #region Q2
            //int[,] studentGrades = new int[3, 4];
            //int num;
            //bool isParsed;
            //for (int i = 0; i < studentGrades.Length; i++)
            //{
            //    int students = i / studentGrades.GetLength(1);
            //    int grades = i % studentGrades.GetLength(1);

            //    do
            //    {
            //        Console.Write($"Enter student {students + 1} grade {grades + 1}: ");
            //        isParsed = int.TryParse(Console.ReadLine(), out num);
            //    }
            //    while (!isParsed);
            //    studentGrades[students, grades] = num;
            //}
            //Console.WriteLine("=================================");
            //int sum = 0;
            //int studentSum = 0;
            //double avg;

            //for (int i = 0; i < studentGrades.Length; i++)
            //{
            //    int rows = i / studentGrades.GetLength(1);
            //    int cols = i % studentGrades.GetLength(1);

            //    int grade = studentGrades[rows, cols];

            //    sum += grade;
            //    studentSum += grade;

            //    if (cols == studentGrades.GetLength(1) - 1)
            //    {
            //        avg = (double)studentSum / studentGrades.GetLength(1);
            //        Console.WriteLine($"Average of student {rows + 1} = {avg}");

            //        studentSum = 0;
            //    }
            //}

            //Console.WriteLine("===========================");

            //avg = (double)sum / studentGrades.Length;

            //Console.WriteLine($"Average of Overall students = {avg}");
            #endregion
            #endregion

        }
    }
}
