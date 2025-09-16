using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace For_While_DoWhile_ile_Faktoriyel_Hesaplama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Pozitif Bir Sayı Giriniz:");
            int sayi = Convert.ToInt32(Console.ReadLine());

            int faktoriyelFor = 1;

            for (int i = 1; i <= sayi; i++)
            {
                faktoriyelFor *= i;
            }

            Console.WriteLine("FaktoriyelFor Döngüsü: {0}! = {1} olur", sayi, faktoriyelFor);

            int faktoriyelWhile = 1;
            int j = 1;

            while (j <= sayi) 
            
            {
                faktoriyelWhile *= j;
                j++;
            }
            Console.WriteLine("FaktoriyelWhile Döngüsü: {0}! = {1} olur", sayi, faktoriyelWhile);

            int faktoriyelDoWhile = 1;
            int k = 1;
            do
            {
                faktoriyelDoWhile *= k;
                k++;
                    

            } while (k <= sayi);
           
            Console.WriteLine("FaktoriyelDoWhile Döngüsü: {0}! = {1} olur", sayi, faktoriyelDoWhile);
            
        }
        
    }
}
