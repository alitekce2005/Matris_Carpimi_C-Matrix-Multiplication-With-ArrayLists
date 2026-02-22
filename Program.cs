using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Matris_Carpimi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ── 1. A MATRİSİ ──────────────────────────────────────────

            Console.Write("A matrisinin satır sayısını girin: ");                                          // T(n) = 1
            int a_matrisi_satir = Convert.ToInt32(Console.ReadLine()); // A'nın kaç satırlı olduğunu tutuyoruz // T(n) = 1
            Console.Write("A matrisinin sütun sayısını girin: ");                                          // T(n) = 1
            int a_matrisi_sutun = Convert.ToInt32(Console.ReadLine()); // A'nın kaç sütunlu olduğunu tutuyoruz // T(n) = 1

            int[,] A_dizisi = new int[a_matrisi_satir, a_matrisi_sutun]; // A matrisinin iskeletini çıkarıyoruz // T(n) = 1
            Console.WriteLine("A matrisinin elemanlarını satır satır girin:");                             // T(n) = 1
            for (int satir = 0; satir < a_matrisi_satir; satir++)                                         // T(n) = i kez döner
                for (int sutun = 0; sutun < a_matrisi_sutun; sutun++)                                     // T(n) = i*j
                {
                    Console.Write($"A[{satir},{sutun}] = ");                                               // T(n) = 1 (her iterasyonda)
                    A_dizisi[satir, sutun] = Convert.ToInt32(Console.ReadLine());                          // T(n) = 1 (her iterasyonda)
                }

            // A'yı yatay ArrayList'lere böl (her satır bir ArrayList)
            ArrayList[] A_ary = new ArrayList[a_matrisi_satir]; // Kaç tane ArrayList oluşturacağımı belirler → satır sayısı kadar  // T(n) = 1
            for (int satir = 0; satir < a_matrisi_satir; satir++)                                         // T(n) = i kez döner
            {
                A_ary[satir] = new ArrayList(); // Her kutuyu (ArrayList'i) tek tek başlatıyoruz           // T(n) = 1 (her iterasyonda)
                for (int sutun = 0; sutun < a_matrisi_sutun; sutun++)                                     // T(n) = i*j
                    A_ary[satir].Add(A_dizisi[satir, sutun]); // O satırdaki her elemanı ilgili ArrayList'e ekliyoruz // T(n) = 1 (her iterasyonda)
            }

            // A ArrayList'lerini yazdır
            Console.WriteLine("\n── A Matrisi ArrayList Gösterimi ──");                                   // T(n) = 1
            for (int satir = 0; satir < a_matrisi_satir; satir++)                                         // T(n) = i kez döner
            {
                Console.Write($"A_ary{satir + 1} = [ ");                                                  // T(n) = 1 (her iterasyonda)
                foreach (var eleman in A_ary[satir]) // ArrayList object sakladığı için var kullanıyoruz, eleman tipi otomatik belirlenir (object de yazabilirmişiz) // T(n) = i*j
                    Console.Write(eleman + " ");                                                           // T(n) = 1 (her iterasyonda)
                Console.WriteLine("]");                                                                    // T(n) = 1 (her iterasyonda)
            }

            // ── 2. B MATRİSİ ──────────────────────────────────────────

            Console.Write("\nB matrisinin satır sayısını girin: ");                                        // T(n) = 1
            int b_matrisi_satir = Convert.ToInt32(Console.ReadLine()); // B'nin kaç satırlı olduğunu tutuyoruz // T(n) = 1
            Console.Write("B matrisinin sütun sayısını girin: ");                                          // T(n) = 1
            int b_matrisi_sutun = Convert.ToInt32(Console.ReadLine()); // B'nin kaç sütunlu olduğunu tutuyoruz // T(n) = 1

            // Matris çarpımı yapılabilme kuralına bakıyoruz
            if (a_matrisi_sutun != b_matrisi_satir)                                                       // T(n) = 1
            {
                Console.WriteLine("HATA: A'nın sütun sayısı B'nin satır sayısına eşit olmalıdır!");       // T(n) = 1
                return;                                                                                    // T(n) = 1
            }

            int[,] B_dizisi = new int[b_matrisi_satir, b_matrisi_sutun]; // Kullanıcının verdiği boyutta B matrisini oluşturuyoruz // T(n) = 1
            Console.WriteLine("B matrisinin elemanlarını satır satır girin:");                             // T(n) = 1
            for (int satir = 0; satir < b_matrisi_satir; satir++)                                         // T(n) = k kez döner
                for (int sutun = 0; sutun < b_matrisi_sutun; sutun++)                                     // T(n) = k*l
                {
                    Console.Write($"B[{satir},{sutun}] = ");                                               // T(n) = 1 (her iterasyonda)
                    B_dizisi[satir, sutun] = Convert.ToInt32(Console.ReadLine()); // Her elemanı sırayla matrise yerleştiriyoruz // T(n) = 1 (her iterasyonda)
                }

            // B'yi dikey ArrayList'lere böl (her sütun bir ArrayList)
            ArrayList[] B_ary = new ArrayList[b_matrisi_sutun]; // Kaç tane ArrayList oluşturacağımı belirler → sütun sayısı kadar  // T(n) = 1
            for (int sutun = 0; sutun < b_matrisi_sutun; sutun++)                                         // T(n) = l kez döner
            {
                B_ary[sutun] = new ArrayList(); // Her kutuyu (ArrayList'i) tek tek başlatıyoruz           // T(n) = 1 (her iterasyonda)
                for (int satir = 0; satir < b_matrisi_satir; satir++)                                     // T(n) = k*l
                    B_ary[sutun].Add(B_dizisi[satir, sutun]); // Aynı sütundaki elemanları yukarıdan aşağıya ekliyoruz (dikey bölme) // T(n) = 1 (her iterasyonda)
            }

            // B ArrayList'lerini yazdır
            Console.WriteLine("\n── B Matrisi ArrayList Gösterimi ──");                                   // T(n) = 1
            for (int sutun = 0; sutun < b_matrisi_sutun; sutun++)                                         // T(n) = l kez döner
            {
                Console.Write($"B_ary{sutun + 1} = [ ");                                                  // T(n) = 1 (her iterasyonda)
                foreach (var eleman in B_ary[sutun]) // ArrayList object sakladığı için var kullanıyoruz  // T(n) = k*l
                    Console.Write(eleman + " ");                                                           // T(n) = 1 (her iterasyonda)
                Console.WriteLine("]");                                                                    // T(n) = 1 (her iterasyonda)
            }

            // ── 3. C MATRİSİ İSKELETİ ─────────────────────────────────

            int c_matrisi_satir = a_matrisi_satir; // C'nin satır sayısı = A'nın satır sayısı             // T(n) = 1
            int c_matrisi_sutun = b_matrisi_sutun; // C'nin sütun sayısı = B'nin sütun sayısı             // T(n) = 1
            int[,] C_dizisi = new int[c_matrisi_satir, c_matrisi_sutun]; // C matrisinin iskeletini oluşturuyoruz // T(n) = 1

            /* Bu kısım ilk yapımda switch-case ile çarpımı yaparken kullandığım kod bloğu, daha sonra optimize edip yukarıdaki gibi tek bir döngüde ortak işlemi yapacak şekilde düzenledim, karşılaştırma açısından bırakıyorum:
            // ── 4. SWITCH-CASE İLE ÇARPIM ──────────────────────────────
            for (int b_sutun_sirasi = 0; b_sutun_sirasi < b_matrisi_sutun; b_sutun_sirasi++)
            {
                for (int a_satir_sirasi = 0; a_satir_sirasi < a_matrisi_satir; a_satir_sirasi++)
                {
                    int case_numarasi = a_satir_sirasi * b_matrisi_sutun + b_sutun_sirasi;
            
                    ArrayList secilen_A_listesi = null;
                    ArrayList secilen_B_listesi = null;
            
                    switch (case_numarasi)
                    {
                        case 0: secilen_A_listesi = A_ary[0]; secilen_B_listesi = B_ary[0]; break;
                        case 1: secilen_A_listesi = A_ary[0]; secilen_B_listesi = B_ary[1]; break;
                        case 2: secilen_A_listesi = A_ary[0]; secilen_B_listesi = B_ary[2]; break;
                        case 3: secilen_A_listesi = A_ary[0]; secilen_B_listesi = B_ary[3]; break;
                        case 4: secilen_A_listesi = A_ary[1]; secilen_B_listesi = B_ary[0]; break;
                        case 5: secilen_A_listesi = A_ary[1]; secilen_B_listesi = B_ary[1]; break;
                        case 6: secilen_A_listesi = A_ary[1]; secilen_B_listesi = B_ary[2]; break;
                        case 7: secilen_A_listesi = A_ary[1]; secilen_B_listesi = B_ary[3]; break;
                        default: Console.WriteLine($"Tanımsız case: {case_numarasi}"); return;
                    }
            
                    // Ortak toplam hesabı (switch dışında)
                    int toplam = 0;
                    for (int eleman_sirasi = 0; eleman_sirasi < secilen_A_listesi.Count; eleman_sirasi++)
                        toplam += Convert.ToInt32(secilen_A_listesi[eleman_sirasi]) * Convert.ToInt32(secilen_B_listesi[eleman_sirasi]);
            
                    C_dizisi[a_satir_sirasi, b_sutun_sirasi] = toplam;
                }
            }*/

            // ── 4. ÇARPIM VE C MATRİSİNİ DOLDURMA ──────────────────────────────

            for (int b_sutun_sirasi = 0; b_sutun_sirasi < b_matrisi_sutun; b_sutun_sirasi++) // Dış döngü: B'nin her sütun listesini sırayla seçiyoruz // T(n) = l kez döner
            {
                for (int a_satir_sirasi = 0; a_satir_sirasi < a_matrisi_satir; a_satir_sirasi++) // İç döngü: A'nın her satır listesini sırayla seçiyoruz // T(n) = i*l
                {

                    ArrayList secilen_A_listesi = A_ary[a_satir_sirasi]; // A matrisinin ArrayList seçimini yapıyoruz // T(n) = 1 (her iterasyonda)
                    ArrayList secilen_B_listesi = B_ary[b_sutun_sirasi]; // B matrisinin ArrayList seçimini yapıyoruz // T(n) = 1 (her iterasyonda)

                    int toplam = 0;                                                                        // T(n) = 1 (her iterasyonda)
                    for (int eleman_sirasi = 0; eleman_sirasi < secilen_A_listesi.Count; eleman_sirasi++) //Count ile sonuna kadar gidiyoruz // T(n) = i*j*l (baskın terim)
                    {
                        int a_elemani = Convert.ToInt32(secilen_A_listesi[eleman_sirasi]); // ArrayList object döndürür, int'e çeviriyoruz // T(n) = 1 (her iterasyonda)
                        int b_elemani = Convert.ToInt32(secilen_B_listesi[eleman_sirasi]); // T(n) = 1 (her iterasyonda)
                        toplam += a_elemani * b_elemani;                                                   // T(n) = 1 (her iterasyonda)
                    }

                    C_dizisi[a_satir_sirasi, b_sutun_sirasi] = toplam;                                    // T(n) = 1 (her iterasyonda)

                    Console.WriteLine($"C[{a_satir_sirasi},{b_sutun_sirasi}] = " +
                                      $"A_ary{a_satir_sirasi + 1} · B_ary{b_sutun_sirasi + 1} = {toplam}"); // Hangi listeler çarpıldı ve sonuç ne oldu? // T(n) = 1 (her iterasyonda)
                }
            }

            // ── 5. MATRİSLERİ YAZDIRMA ────────────────────────────────

            Console.WriteLine("\n── A Matrisi ──");                                                        // T(n) = 1
            MatrisYazdir(A_dizisi, a_matrisi_satir, a_matrisi_sutun);                                     // T(n) = i*j

            Console.WriteLine("\n── B Matrisi ──");                                                        // T(n) = 1
            MatrisYazdir(B_dizisi, b_matrisi_satir, b_matrisi_sutun);                                     // T(n) = k*l

            Console.WriteLine("\n── C = A x B Matrisi ──");                                                // T(n) = 1
            MatrisYazdir(C_dizisi, c_matrisi_satir, c_matrisi_sutun);                                     // T(n) = i*l

            Console.ReadKey();                                                                             // T(n) = 1
        }

        static void MatrisYazdir(int[,] matris, int satir_sayisi, int sutun_sayisi)
        {
            for (int satir = 0; satir < satir_sayisi; satir++)                                            // T(n) = satir_sayisi kez döner
            {
                for (int sutun = 0; sutun < sutun_sayisi; sutun++)                                        // T(n) = satir_sayisi * sutun_sayisi
                    Console.Write($"{matris[satir, sutun],5}");                                           // T(n) = 1 (her iterasyonda)
                Console.WriteLine();                                                                      // T(n) = 1 (her iterasyonda)
            }
        }
    }
}