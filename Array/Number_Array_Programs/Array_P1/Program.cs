using System;

class ArrayProblems
{
    public void Menu()
    {
        Console.WriteLine("1.Find Maximum and Minimum");
        Console.WriteLine("2.Reverse Array (Without Using Reverse Method)");
        Console.WriteLine("3.Count Even & Odd Numbers");
        Console.WriteLine("4.Find Second Largest Element");
        Console.WriteLine("5.Prime Number");
        Console.WriteLine("6.Bubble Sort");

    
    }
    public int[] Array_Input() //1.For first option 
    {
        Console.WriteLine("Enter the size of an array:");
        int size = Convert.ToInt32(Console.ReadLine());
        int[] arr = new int[size];
        for(int i = 0; i < size; i++)
        {
            Console.WriteLine("Enter No to pass inside an array:");
            int no = Convert.ToInt32(Console.ReadLine());
            arr[i] = no;
        }
        for(int index = 0;index < size; index++)
        {
            Console.Write(arr[index]+",");
        }
        return arr;
    }
    public void Find_Max_Min() //1.Find Max and Min
    {
        int[] arr = Array_Input();
        int max = arr[0];
        
        for(int i = 0; i < arr.Length; i++)
        {
            if (arr[i] >= max)
            {
                max = arr[i];
            }
        }

        int min = arr[0];
        for(int i = 0; i < arr.Length; i++)
        {
            if (arr[i] <= min)
            {
                min = arr[i];

            }
        }

        Console.WriteLine();
        Console.WriteLine("Minimum number from the array:"+min);
        Console.WriteLine("Maximum number from the array:"+max);
     }
    public void ReverseArray()
    {
        int[] arr = Array_Input();
        int size = arr.Length;
        int i = 0;
        int loop = arr.Length-1;
        int[] new_arr = new int[size];
        while(loop >= 0)
        {
            new_arr[i] = arr[loop];
            i++;
            loop--;
        }
        Console.WriteLine();
        Console.WriteLine("After Reverse");
        for(int index = 0; index < new_arr.Length; index++)
        {
            Console.Write(new_arr[index]+",");
        }
    }
    public void CountEvenOdd()
    {
        int[] arr = Array_Input();
        int even_count = 0;
        int odd_count = 0;
        for(int index = 0; index < arr.Length; index++)
        {
            if(arr[index]%2 == 0)
            {
                even_count += 1;
            }
            else
            {
                odd_count += 1;
            }
        }
        Console.WriteLine();
        Console.WriteLine("Count of Even Numbers in the Array:"+even_count);
        Console.WriteLine("Count of Odd Numbers in the Array:"+odd_count);
    }
    public void SecondLargest()
    {
        int[] arr = Array_Input();
        int max = 0;
        int second_max = 0;

        if (arr[0] > arr[1])
        {
            max = arr[0];
            second_max = arr[1];
        }
        else
        {
            max = arr[1];
            second_max = arr[0];
        }

        for(int index = 2; index < arr.Length; index++)
        {
            if(arr[index] > max)
            {
                second_max = max;
                max = arr[index];
            }
            else if(arr[index] > second_max)
            {
                second_max = arr[index];
            }
        }
        Console.WriteLine("Second Largest from the array:"+second_max);
        
    }
    public void PrimeNumber()
    {
        int range;
        int count = 0;
        Console.WriteLine();
        Console.Write("Enter the Range of the Prime number:");
        range = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Prime Numbers are:");
        for(int no = 2; no <= range; no++)
        {
            count = 0;
            for(int i = 1; i <= no; i++)
            {
                if (no % i == 0)
                {
                    count += 1;
                }
            }
            if(count == 2)
            {
                Console.Write(no+",");
            }
        }
    }
    public void BubbleSort()
    {
        int tmp = 0;
        int[] arr = Array_Input();
        for(int i = 0; i < arr.Length; i++)
        {
            for(int j = 0; j < arr.Length-1; j++)
            {
                if (arr[j] > arr[j+1])
                {
                    tmp = arr[j];
                    arr[j] = arr[j+1];
                    arr[j+1] = tmp;
                }
            }
        }
        Console.WriteLine();
        Console.WriteLine("After Sorting:");
        for(int index = 0; index < arr.Length; index++)
        {
            Console.Write(arr[index]+",");
        }
    }
}
class Program
{
    static void Main(string [] args)
    {
        ArrayProblems ap = new ArrayProblems();
        ap.Menu(); 
        int ch; 
        Console.WriteLine("Enter Choice:");
        ch = Convert.ToInt32(Console.ReadLine());
        switch (ch)
        {
            case 1:
            ap.Find_Max_Min(); 
            break;

            case 2:
            ap.ReverseArray();
            break;

            case 3:
            ap.CountEvenOdd();
            break;

            case 4:
            ap.SecondLargest();
            break;

            case 5:
            ap.PrimeNumber();
            break;

            case 6:
            ap.BubbleSort();
            break;

            default:
            Console.WriteLine("Enter Valid choice as per the list");
            break;

        }
    }
}