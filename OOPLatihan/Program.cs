using System;
using System.Collections.Generic;
using System.Linq;

List<Kendaraan> data_kendaraan = new List<Kendaraan>()
{
    new Kendaraan("Vario", 125000, "N 1234 A"),
    new Kendaraan("NMax", 150000, "N 5478 B"),
    new Mobil("Civic", 500000, "N 8765 C"),
    new Mobil("Avanza", 400000, "N 2222 E"),
    new MiniBus("Elf", 300000, "N 1111 D")
};

while (true)
{
    Console.WriteLine("---Rental Murah Malang");
    Console.WriteLine("\nDaftar Kendaraan");

    foreach (var dk in data_kendaraan)
    {
        dk.tampilkanInfo();
    }

    Console.WriteLine("/Pilih menu:");
    Console.WriteLine("1. Sewa\n2. Kembali\n3. Keluar");
    Console.Write("Pilihan Anda: ");
    string pilihan = Console.ReadLine() ?? "";

    if (pilihan == "1")
    {
        Console.Write("\nInput nama kendaraan: ");
        string nama_Kendaraan = Console.ReadLine() ?? "";

        var cari_Kendaraan = data_kendaraan.FirstOrDefault(ck =>
            string.Equals(nama_Kendaraan, ck.NamaKendaraan, StringComparison.OrdinalIgnoreCase));

        if (cari_Kendaraan == null)
        {
            Console.WriteLine("\nKendaraan tidak ditemukan");
        }
        else if (cari_Kendaraan.IsAvailable)
        {
            Console.Write("\nInput jumlah hari sewa: ");
            int hari = int.Parse(Console.ReadLine() ?? "0");

            double total_sewa = cari_Kendaraan.hitungtotal(hari);

            cari_Kendaraan.ubahstatus();

            Console.WriteLine($"Total Pembayaran sewa: Rp {total_sewa}");
        }
        else
        {
            Console.WriteLine("\nKendaraaan tidak tersedia");
        }
    }
    else if (pilihan == "2")
    {
        Console.Write("\nInput nama kendaraan: ");
        string nama_Kendaraan = Console.ReadLine() ?? "";

        var cari_Kendaraan = data_kendaraan.FirstOrDefault(ck =>
            string.Equals(nama_Kendaraan, ck.NamaKendaraan, StringComparison.OrdinalIgnoreCase));

        if (cari_Kendaraan == null)
        {
            Console.WriteLine("\nKendaraan tidak ditemukan");
        }
        else if (!cari_Kendaraan.IsAvailable)
        {
            cari_Kendaraan.ubahstatus();

            Console.WriteLine("\nKendaraan berhasil dikembalikan");
        }
    }
    else if (pilihan == "3")
    {
        Console.WriteLine("\nTekan ENTER untuk menutup aplikasi");
        Console.ReadLine();
        break;
    }
    else
    {
        Console.WriteLine("\nPilihan Invalid");
    }
}

class Kendaraan
{
    protected string _namaKendaraan;
    protected double _hargaSewaPerHari;
    protected string _nomerPolisi;
    protected bool _isAvailable; // FIXED

    public Kendaraan(string nama_Kendaraan, double harga_Sewa, string nomer_Polisi)
    {
        _namaKendaraan = nama_Kendaraan;
        _hargaSewaPerHari = harga_Sewa;
        _nomerPolisi = nomer_Polisi;
        _isAvailable = true;
    }

    public string NamaKendaraan
    {
        get { return _namaKendaraan; }
        set { _namaKendaraan = value; }
    }

    public double HargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (value > 0)
                _hargaSewaPerHari = value;
            else
                Console.WriteLine("Harga sewa harus lebih dari 0");
        }
    }

    public string NomerPolisi
    {
        get { return _nomerPolisi; }
    }

    public bool IsAvailable 
    {
        get { return _isAvailable; }
    }

    public void tampilkanInfo()
    {
        Console.WriteLine($"Nama Kendaraan: {_namaKendaraan}");
        Console.WriteLine($"Harga Sewa Per Hari: {_hargaSewaPerHari}");
        Console.WriteLine($"Nomer Polisi: {_nomerPolisi}");
        Console.WriteLine($"Ketersediaan: {(_isAvailable ? "Tersedia" : "Tidak Tersedia")}");
    }

    public void ubahstatus()
    {
        _isAvailable = !_isAvailable;
    }

    public virtual double hitungtotal(int jumlahHari)
    {
        return _hargaSewaPerHari * jumlahHari;
    }
}

class Mobil : Kendaraan
{
    private double _biayaAsuransi;

    public Mobil(string nama_Kendaraan, double harga_Sewa, string nomer_Polisi)
        : base(nama_Kendaraan, harga_Sewa, nomer_Polisi)
    {
        _biayaAsuransi = 50000;
    }

    public override double hitungtotal(int jumlahHari)
    {
        return base.hitungtotal(jumlahHari) + _biayaAsuransi;
    }
}

class MiniBus : Kendaraan
{
    private double _biayaSopir;

    public MiniBus(string nama_Kendaraan, double harga_Sewa, string nomer_Polisi)
        : base(nama_Kendaraan, harga_Sewa, nomer_Polisi)
    {
        _biayaSopir = 100000;
    }

    public override double hitungtotal(int jumlahHari)
    {
        return base.hitungtotal(jumlahHari) * _biayaSopir * jumlahHari;
    }
}
