

using System;
using System.Collections.Generic;

int lamaHari = 5;
BukuReferensi buku = new BukuReferensi("Joko", "A102", "Ensiklopedia", 8000, 10000);
buku.TampilInfo();
Console.WriteLine($"Total Biaya: Rp {buku.HitungBiayaPinjam(lamaHari)}");
RiwayatPinjam riwayat = new RiwayatPinjam();
riwayat.TambahPinjam("Referensi", lamaHari, "15-10-2025");
riwayat.CetakRiwayat();

// CLASS DEFINITIONS
abstract class PinjamBuku
{
    private string namaAnggota;
    private string idAnggota;
    private string judulBuku;

    public PinjamBuku(string namaAnggota, string idAnggota, string judulBuku)
    {
        this.namaAnggota = namaAnggota;
        this.idAnggota = idAnggota;
        this.judulBuku = judulBuku;
    }

    public string GetNamaAnggota() => namaAnggota;
    public string GetIdAnggota() => idAnggota;
    public string GetJudulBuku() => judulBuku;
    public void SetNamaAnggota(string nama) => namaAnggota = nama;
    public void SetIdAnggota(string id) => idAnggota = id;
    public void SetJudulBuku(string judul) => judulBuku = judul;

    public void TampilInfo()
    {
        Console.WriteLine($"Anggota: {namaAnggota} | ID: {idAnggota} | Buku: {judulBuku}");
    }
    public abstract double HitungBiayaPinjam(int lamaHari);
}

class BukuReguler : PinjamBuku
{
    public double BiayaPerHari { get; set; }

    public BukuReguler(string namaAnggota, string idAnggota, string judulBuku, double biayaPerHari)
        : base(namaAnggota, idAnggota, judulBuku)
    {
        BiayaPerHari = biayaPerHari;
    }

    public override double HitungBiayaPinjam(int lamaHari)
    {
        return lamaHari * BiayaPerHari;
    }
}

class BukuReferensi : PinjamBuku
{
    public double BiayaPerHari { get; set; }
    public double BiayaAsuransi { get; set; }

    public BukuReferensi(string namaAnggota, string idAnggota, string judulBuku, double biayaPerHari, double biayaAsuransi)
        : base(namaAnggota, idAnggota, judulBuku)
    {
        BiayaPerHari = biayaPerHari;
        BiayaAsuransi = biayaAsuransi;
    }

    public override double HitungBiayaPinjam(int lamaHari)
    {
        return (lamaHari * BiayaPerHari) + BiayaAsuransi;
    }
}

class RiwayatPinjam
{
    private List<string> riwayat = new List<string>();

    public void TambahPinjam(string jenisBuku, int lamaHari, string tanggalPinjam)
    {
        riwayat.Add($"{jenisBuku} | {lamaHari} hari | {tanggalPinjam}");
    }

    public void CetakRiwayat()
    {
        for (int i = 0; i < riwayat.Count; i++)
            Console.WriteLine($"{i + 1}. {riwayat[i]}");
    }
}