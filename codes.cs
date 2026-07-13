using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_3
{
    internal class Program
    {
        static int Main(string[] args)
        {
            //params
            Console.WriteLine(topla(2,3,1,4,5,6)); // egerki sayi yazmaya devam etseydik ve asagida cagirdigimiz degisken sayisini gecseydi kodumuz hata vericekti
            // parantezin icine ne kadar yazilacagini tahmin edemeyiz ve bunun icin params kullanmaliyiz

            Console.ReadLine();

            return 0;
            
        }
        static int topla(params int[] sayilar)// params i kullandigimiz icin ne kadar sayi yazarsak yazalim kodumuz her zaman calisacaktir.
         // bir metodda birden fazla params kullanilamaz
         // params a vereceginiz dizi cok boyutlu olmamali
         /*
          static int deneme(int y,params int[] x) boyle bir durumda params her zaman sonda olmaliki ilk once degiskenimizi alip sonrasinda geriye kalanlar paramsa girmeli
         {return 1;}
          */
        {
            int toplam = 0;

            foreach (var item in sayilar)
            {
                toplam += item;
            }
            return toplam;
        }
       /*
       static int topla(int sayi1, int sayi2, int sayi3)
        {
            return sayi1 + sayi2 + sayi3;
        }
       */
    }
}
