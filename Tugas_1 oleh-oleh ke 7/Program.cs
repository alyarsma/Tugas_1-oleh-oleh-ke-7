using System;
using System.Collections.Generic;

abstract class Kendaraan
{
    private string NomorPlat;
    private string Merk;
    private string Warna;
    private double HargaSewa;
    private int DurasiSewa;

    public Kendaraan(string nomorPlat, string merk, string warna, double hargaSewa, int durasiSewa)
    {
        NomorPlat = nomorPlat;
        Merk = merk;
        Warna = warna;
        HargaSewa = hargaSewa;
        DurasiSewa = durasiSewa;
    }

    public string GetInfo()
    {
        return $"Plat: {NomorPlat}, Merk: {Merk}, Warna: {Warna}, Durasi: {DurasiSewa} hari";
    }

    public int GetDurasiSewa() => DurasiSewa;
    public double GetHargaSewa() => HargaSewa;

    public abstract double HitungBiayaSewa(int telat);

    // Overload tanpa parameter (anggap tidak telat)
    public double HitungBiayaSewa() => HitungBiayaSewa(0);
}

class Mobil : Kendaraan
{
    public Mobil(string plat, string merk, string warna, int durasi)
        : base(plat, merk, warna, 300000, durasi) { }

    public override double HitungBiayaSewa(int telat)
    {
        double biaya = (GetHargaSewa() * GetDurasiSewa()) + 100000; // Asuransi
        biaya += telat * 50000;
        return biaya;
    }
}

class Motor : Kendaraan
{
    public Motor(string plat, string merk, string warna, int durasi)
        : base(plat, merk, warna, 100000, durasi) { }

    public override double HitungBiayaSewa(int telat)
    {
        double biaya = (GetHargaSewa() * GetDurasiSewa()) - 50000; // Diskon
        biaya += telat * 50000;
        return biaya;
    }
}

class Bus : Kendaraan
{
    public Bus(string plat, string merk, string warna, int durasi)
        : base(plat, merk, warna, 500000, durasi) { }

    public override double HitungBiayaSewa(int telat)
    {
        double biaya = (GetHargaSewa() * GetDurasiSewa()) + 200000; // Sopir
        biaya += telat * 50000;
        return biaya;
    }
}

// --- Factory versi if-else tanpa switch dan dictionary ---
class KendaraanFactory
{
    public static Kendaraan BuatKendaraan(string jenis, string plat, string merk, string warna, int durasi)
    {
        jenis = jenis.ToLower();

        if (jenis == "mobil")
            return new Mobil(plat, merk, warna, durasi);
        else if (jenis == "motor")
            return new Motor(plat, merk, warna, durasi);
        else if (jenis == "bus")
            return new Bus(plat, merk, warna, durasi);
        else
            throw new Exception("Jenis kendaraan tidak valid!");
    }
}

class Program
{
    static void Main()
    {
        List<Kendaraan> daftarKendaraan = new();

        Console.Write("Masukkan jumlah kendaraan yang ingin disewa: ");
        int jumlah = int.Parse(Console.ReadLine());

        for (int i = 0; i < jumlah; i++)
        {
            Console.WriteLine($"\nData kendaraan ke-{i + 1}:");
            Console.Write("Jenis Kendaraan (Mobil/Motor/Bus): ");
            string jenis = Console.ReadLine();

            Console.Write("Nomor Plat: ");
            string plat = Console.ReadLine();

            Console.Write("Merk: ");
            string merk = Console.ReadLine();

            Console.Write("Warna: ");
            string warna = Console.ReadLine();

            Console.Write("Durasi sewa (hari): ");
            int durasi = int.Parse(Console.ReadLine());

            try
            {
                Kendaraan k = KendaraanFactory.BuatKendaraan(jenis, plat, merk, warna, durasi);
                daftarKendaraan.Add(k);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                i--; // ulangi input kalau salah
            }
        }

        Console.WriteLine("HASIL PERHITUNGAN BIAYA SEWA");
        foreach (var k in daftarKendaraan)
        {
            Console.WriteLine($"{k.GetInfo()}");
            Console.Write("Masukkan jumlah hari telat untuk Toyota (G345K), tekan Enter jika tidak telat: ");
            int telat = int.Parse(Console.ReadLine());

            Console.WriteLine("Kendaraan Toyota - G345K");
            Console.WriteLine($"Biaya tanpa keterlambatan (tanpa telat) : Rp{k.HitungBiayaSewa():N0}");
            Console.WriteLine($"Biaya dengan keterlambatan (telat 2 hari): Rp{k.HitungBiayaSewa(telat):N0}");
        }
        Console.ReadLine();
    }
}
