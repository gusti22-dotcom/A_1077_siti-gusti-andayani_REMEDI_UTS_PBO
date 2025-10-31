using System;
using System.Collections.Generic;

namespace SistemGudangApp
{
    interface ITransaksi
    {
        bool BarangMasuk(int jumlah);
        bool BarangKeluar(int jumlah);
    }

    abstract class Barang : ITransaksi
    {
        private string kodeBarang;
        private string namaBarang;
        private int stok;

        public string KodeBarang { get => kodeBarang; }

        public string NamaBarang
        {
            get => namaBarang;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    namaBarang = value;
            }
        }

        public int Stok { get => stok; protected set => stok = value; }

        public Barang(string kode, string nama, int stokAwal)
        {
            if (string.IsNullOrWhiteSpace(kode)) throw new ArgumentException("Kode tidak boleh kosong.");
            kodeBarang = kode;
            NamaBarang = nama;
            stok = Math.Max(0, stokAwal);
        }

        public virtual bool BarangMasuk(int jumlah)
        {
            if (jumlah <= 0)
            {
                Console.WriteLine("Jumlah barang masuk harus lebih dari 0!");
                return false;
            }

            Stok += jumlah;
            Console.WriteLine($"{jumlah} unit '{NamaBarang}' berhasil ditambahkan. Stok sekarang: {Stok}");
            return true;
        }

        public virtual bool BarangKeluar(int jumlah)
        {
            if (jumlah <= 0)
            {
                Console.WriteLine("Jumlah barang keluar harus lebih dari 0!");
                return false;
            }
            if (jumlah > Stok)
            {
                Console.WriteLine("Jumlah barang keluar melebihi stok yang tersedia!");
                return false;
            }

            Stok -= jumlah;
            Console.WriteLine($"{jumlah} unit '{NamaBarang}' berhasil dikeluarkan. Stok sekarang: {Stok}");
            return true;
        }

        public virtual void TampilkanInfo()
        {
            Console.WriteLine($"Kode: {KodeBarang} | Nama: {NamaBarang} | Stok: {Stok}");
        }
    }

    class BarangUmum : Barang
    {
        public BarangUmum(string kode, string nama, int stokAwal)
            : base(kode, nama, stokAwal) { }

        public override void TampilkanInfo()
        {
            Console.WriteLine($"[Umum] {KodeBarang} - {NamaBarang} | Stok: {Stok}");
        }
    }

    class BarangMudahPecah : Barang
    {
        public BarangMudahPecah(string kode, string nama, int stokAwal)
            : base(kode, nama, stokAwal) { }

        public override bool BarangKeluar(int jumlah)
        {
            if (jumlah > 10)
            {
                Console.WriteLine("Barang mudah pecah hanya boleh keluar maksimal 10 unit per transaksi!");
                return false;
            }

            return base.BarangKeluar(jumlah);
        }

        public override void TampilkanInfo()
        {
            Console.WriteLine($"[Mudah Pecah] {KodeBarang} - {NamaBarang} | Stok: {Stok}");
        }
    }

    class SistemGudang
    {
        private List<Barang> daftarBarang = new List<Barang>();
        private List<string> riwayatTransaksi = new List<string>();

        public bool TambahBarang(Barang barang)
        {
            if (barang == null) return false;
            if (daftarBarang.Exists(b => b.KodeBarang.Equals(barang.KodeBarang, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Gagal menambahkan: kode barang sudah ada.");
                return false;
            }

            daftarBarang.Add(barang);
            Console.WriteLine("Barang berhasil ditambahkan ke gudang.");
            return true;
        }

        public bool UbahNamaBarang(string kode, string namaBaru)
        {
            var barang = daftarBarang.Find(b => b.KodeBarang.Equals(kode, StringComparison.OrdinalIgnoreCase));
            if (barang == null)
            {
                Console.WriteLine("Barang dengan kode tersebut tidak ditemukan!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(namaBaru))
            {
                Console.WriteLine("Nama baru tidak valid!");
                return false;
            }
            barang.NamaBarang = namaBaru;
            Console.WriteLine("Nama barang berhasil diubah.");
            return true;
        }

        public void LihatSemuaBarang()
        {
            Console.WriteLine("\n=== DAFTAR BARANG DI GUDANG ===");
            if (daftarBarang.Count == 0)
            {
                Console.WriteLine("Belum ada barang tersimpan.");
                return;
            }
            foreach (var b in daftarBarang)
            {
                b.TampilkanInfo();
            }
        }

        public void TransaksiMasuk(string kode, int jumlah)
        {
            var barang = daftarBarang.Find(b => b.KodeBarang.Equals(kode, StringComparison.OrdinalIgnoreCase));
            if (barang == null)
            {
                Console.WriteLine("Barang tidak ditemukan!");
                return;
            }

            bool berhasil = barang.BarangMasuk(jumlah);
            if (berhasil)
            {
                riwayatTransaksi.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | IN  | {barang.KodeBarang} | {barang.NamaBarang} | +{jumlah}");
            }
        }

        public void TransaksiKeluar(string kode, int jumlah)
        {
            var barang = daftarBarang.Find(b => b.KodeBarang.Equals(kode, StringComparison.OrdinalIgnoreCase));
            if (barang == null)
            {
                Console.WriteLine("Barang tidak ditemukan!");
                return;
            }

            bool berhasil = barang.BarangKeluar(jumlah);
            if (berhasil)
            {
                riwayatTransaksi.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | OUT | {barang.KodeBarang} | {barang.NamaBarang} | -{jumlah}");
            }
        }

        public void LihatRiwayat()
        {
            Console.WriteLine("\n=== RIWAYAT TRANSAKSI ===");
            if (riwayatTransaksi.Count == 0)
            {
                Console.WriteLine("Belum ada transaksi.");
                return;
            }
            foreach (var r in riwayatTransaksi)
            {
                Console.WriteLine(r);
            }
        }

        public void RingkasanStok()
        {
            Console.WriteLine("\n=== RINGKASAN STOK ===");
            if (daftarBarang.Count == 0)
            {
                Console.WriteLine("Belum ada barang tersimpan.");
                return;
            }
            foreach (var b in daftarBarang)
            {
                Console.WriteLine($"{b.KodeBarang} | {b.NamaBarang} : {b.Stok} unit");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SistemGudang gudang = new SistemGudang();

            gudang.TambahBarang(new BarangUmum("B001", "Laptop", 20));
            gudang.TambahBarang(new BarangMudahPecah("B002", "Gelas Kaca", 30));

            bool jalan = true;
            while (jalan)
            {
                Console.WriteLine("\n===== SISTEM MANAJEMEN WAREHOUSE =====");
                Console.WriteLine("1. Tambah Barang");
                Console.WriteLine("2. Ubah Nama Barang");
                Console.WriteLine("3. Lihat Daftar Barang");
                Console.WriteLine("4. Barang Masuk (IN)");
                Console.WriteLine("5. Barang Keluar (OUT)");
                Console.WriteLine("6. Lihat Riwayat Transaksi");
                Console.WriteLine("7. Ringkasan Stok");
                Console.WriteLine("0. Keluar");
                Console.Write("Pilih menu: ");
                string pilihan = Console.ReadLine();

                switch (pilihan)
                {
                    case "1":
                        TambahBarangInput(gudang);
                        break;
                    case "2":
                        UbahNamaInput(gudang);
                        break;
                    case "3":
                        gudang.LihatSemuaBarang();
                        break;
                    case "4":
                        TransaksiMasukInput(gudang);
                        break;
                    case "5":
                        TransaksiKeluarInput(gudang);
                        break;
                    case "6":
                        gudang.LihatRiwayat();
                        break;
                    case "7":
                        gudang.RingkasanStok();
                        break;
                    case "0":
                        jalan = false;
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak valid. Silakan coba lagi.");
                        break;
                }
            }

            Console.WriteLine("Terima kasih telah menggunakan sistem. Tekan Enter untuk keluar.");
            Console.ReadLine();
        }

        static void TambahBarangInput(SistemGudang gudang)
        {
            Console.Write("Masukkan kode barang: ");
            string kode = Console.ReadLine().Trim();
            Console.Write("Masukkan nama barang: ");
            string nama = Console.ReadLine().Trim();

            Console.Write("Masukkan stok awal: ");
            if (!int.TryParse(Console.ReadLine(), out int stokAwal) || stokAwal < 0)
            {
                Console.WriteLine("Stok awal harus berupa angka >= 0.");
                return;
            }

            Console.Write("Jenis barang (1 = Umum, 2 = Mudah Pecah): ");
            string jenis = Console.ReadLine().Trim();
            if (jenis == "1")
            {
                gudang.TambahBarang(new BarangUmum(kode, nama, stokAwal));
            }
            else if (jenis == "2")
            {
                gudang.TambahBarang(new BarangMudahPecah(kode, nama, stokAwal));
            }
            else
            {
                Console.WriteLine("Jenis tidak valid.");
            }
        }

        static void UbahNamaInput(SistemGudang gudang)
        {
            Console.Write("Masukkan kode barang yang ingin diubah: ");
            string kode = Console.ReadLine().Trim();
            Console.Write("Masukkan nama baru: ");
            string namaBaru = Console.ReadLine().Trim();
            gudang.UbahNamaBarang(kode, namaBaru);
        }

        static void TransaksiMasukInput(SistemGudang gudang)
        {
            Console.Write("Masukkan kode barang: ");
            string kode = Console.ReadLine().Trim();
            Console.Write("Jumlah barang masuk: ");
            if (!int.TryParse(Console.ReadLine(), out int jumlah) || jumlah <= 0)
            {
                Console.WriteLine("Jumlah harus berupa angka > 0.");
                return;
            }
            gudang.TransaksiMasuk(kode, jumlah);
        }

        static void TransaksiKeluarInput(SistemGudang gudang)
        {
            Console.Write("Masukkan kode barang: ");
            string kode = Console.ReadLine().Trim();
            Console.Write("Jumlah barang keluar: ");
            if (!int.TryParse(Console.ReadLine(), out int jumlah) || jumlah <= 0)
            {
                Console.WriteLine("Jumlah harus berupa angka > 0.");
                return;
            }
            gudang.TransaksiKeluar(kode, jumlah);
        }
    }
}
