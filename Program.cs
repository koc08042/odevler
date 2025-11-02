using System.ComponentModel;
using System.Security.AccessControl;

namespace odev
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Enes Efe KOÇ
            

            Console.WriteLine("Değeri girin");
            int genislik = int.Parse(Console.ReadLine());
            int[,] matris = new int[genislik, genislik];
            Random random = new Random();
            int asaltoplam = 0;
            int yardimtoplam = 0;
            int negatif = 0;

            for (int i = 0; i < genislik; i++)
            {
                for (int j = 0; j < genislik; j++)
                {
                    matris[j, i] = random.Next(-9, 10);
                }
            }

            for (int i = 0; i < genislik; i++)
            {
                for (int j = 0; j < genislik; j++)
                {
                    Console.Write("[" + matris[j, i] + "] ");
                    if (i == j)
                        asaltoplam += matris[j, i];

                    if (j + i == genislik - 1)
                        yardimtoplam += matris[j, i];

                    if (matris[j, i] < 0)
                        negatif++;

                }
                Console.WriteLine();
            }

            Console.WriteLine("Asal köşegen toplamı = " + asaltoplam);
            Console.WriteLine("Yardımcı köşegen toplamı = " + yardimtoplam);
            Console.WriteLine("Negatif sayısı = " + negatif);

            int elemansayisi = genislik * genislik;
            int[] tekrarsayisi = new int[elemansayisi];
            int sayi = 0;
            int index = 0;
            int[] sayilar = new int[genislik * genislik];

            for (int i = 0; i < genislik; i++)
            {
                for (int j = 0; j < genislik; j++)
                {
                    sayi = matris[j, i];
                    tekrarsayisi[index] = 0;
                    sayilar[index] = sayi;

                    for (int k = 0; k < genislik; k++)
                    {
                        for (int l = 0; l < genislik; l++)
                        {
                            if (sayi == matris[l, k])
                            {
                                tekrarsayisi[index]++;
                            }
                        }
                    }

                    index++;
                }
            }

            int encok = 0;
            int encoksayi = 0;
            for (int i = 0; i < tekrarsayisi.Length; i++)
            {
                if (tekrarsayisi[i] > encok)
                {
                    encok = tekrarsayisi[i];
                    encoksayi = sayilar[i];
                }
                else if (tekrarsayisi[i] == encok && sayilar[i] < encoksayi)
                {
                    encoksayi = sayilar[i];
                }
            }

            Console.WriteLine("Dizi de en çok tekrar eden sayi = " + encoksayi + " ---- " + encok + " kere tekrar etti.");

            int sayi2;
            bool asalVarMi = false;
            for (int i = 0; i < genislik; i++)
            {
                for (int j = 0; j < genislik; j++)
                {
                    sayi2 = matris[i, j];

                    if (sayi2 > 1)
                    {
                        bool asal = true;

                        for (int k = 2; k <= Math.Sqrt(sayi2); k++)
                        {
                            if (sayi2 % k == 0)
                            {
                                asal = false;
                                break;
                            }
                        }

                        if (asal == true)
                        {
                            Console.WriteLine(sayi2 + " Asal bir sayıdır.");
                            asalVarMi = true;
                        }
                    }
                }
            }

            if (asalVarMi == false)
                Console.WriteLine("Asal sayi yoktur.");

            // Hocam burası fazla olmadı :)
            int[,] yeni = new int[genislik, genislik];

            for (int i = 0; i < genislik; i++)
            {
                for (int j = 0; j < genislik; j++)
                {
                    yeni[i, j] = matris[j, genislik - 1 - i];
                }
            }

            Console.WriteLine("90 derece döndürülmüş matris:");
            for (int i = 0; i < genislik; i++)
            {
                for (int j = 0; j < genislik; j++)
                {
                    Console.Write("[" + yeni[i, j] + "] ");
                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
