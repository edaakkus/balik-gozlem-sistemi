using System;
using System.Collections.Generic;

// Canli (Temel Sınıf)
public class Canli
{
    public string TurAdi { get; set; }
    public int Yas { get; set; }
    public double Boy { get; set; } // cm
    public double Agirlik { get; set; } // kg

    public Canli(string turAdi, int yas, double boy, double agirlik)
    {
        TurAdi = turAdi;
        Yas = yas;
        Boy = boy;
        Agirlik = agirlik;
    }

    public virtual void HareketEt()
    {
        Console.WriteLine( TurAdi + " hareket ediyor.");
    }

    public virtual void BilgiGoster()
    {
        Console.WriteLine("Tür: " + TurAdi + ", Yaş: " + Yas + ", Boy: " + Boy + " cm , Ağırlık: " + Agirlik + " kg");
    }
}

// Balik (Canli'dan Türeyen Sınıf)
public class Balik : Canli
{
    public string YasamAlani { get; set; }
    public string BeslenmeTipi { get; set; }
    public List<string> Davranislar { get; set; }

    public Balik(string turAdi, int yas, double boy, double agirlik, string yasamAlani, string beslenmeTipi)
        : base(turAdi, yas, boy, agirlik)
    {
        YasamAlani = yasamAlani;
        BeslenmeTipi = beslenmeTipi;
        Davranislar = new List<string>();
    }

    public double YuzmeHizi()
    {
        return Boy * 0.1; // Örnek hız hesaplama (m/s)
    }

    public void SesCikar()
    {
        Console.WriteLine(TurAdi + " bir ses çıkarıyor.");
    }

    public override void BilgiGoster()
    {
        base.BilgiGoster();
        Console.WriteLine("Yaşam Alanı: " + YasamAlani + ", Beslenme Tipi: " + BeslenmeTipi);
    }
}

// VeriYonetimi
public class VeriYonetimi
{
    public List<string> VeriTabani { get; set; }
    public List<string> Kayitlar { get; set; }

    public VeriYonetimi()
    {
        VeriTabani = new List<string>();
        Kayitlar = new List<string>();
    }

    public void VeriEkle(string veri)
    {
        VeriTabani.Add(veri);
        Console.WriteLine("Yeni veri eklendi.");
    }

    public void VeriSil(string veri)
    {
        VeriTabani.Remove(veri);
        Console.WriteLine("Veri silindi.");
    }

    public void VeriAnalizEt()
    {
        Console.WriteLine("Veriler analiz ediliyor...");
    }

}

// EkipUyesi
public class EkipUyesi
{
    public string AdSoyad { get; set; }
    public string UzmanlikAlani { get; set; }
    public List<string> Gorevler { get; set; }

    public EkipUyesi(string adSoyad, string uzmanlikAlani)
    {
        AdSoyad = adSoyad;
        UzmanlikAlani = uzmanlikAlani;
        Gorevler = new List<string>();
    }

    public void GorevEkle(string gorev)
    {
        Gorevler.Add(gorev);
        Console.WriteLine("Yeni görev eklendi.");
    }

    public void GorevListele()
    {
        Console.WriteLine($"{AdSoyad} için görev listesi:");
        foreach (var gorev in Gorevler)
        {
            Console.WriteLine($"- {gorev}");
        }
    }
}

// Tuzak
public class Tuzak
{
    public string Lokasyon { get; set; }
    public DateTime KurulumTarihi { get; set; }
    public List<Balik> Baliklar { get; set; }

    public Tuzak(string lokasyon, DateTime kurulumTarihi)
    {
        Lokasyon = lokasyon;
        KurulumTarihi = kurulumTarihi;
        Baliklar = new List<Balik>();
    }

    public void BalikEkle(Balik balik)
    {
        Baliklar.Add(balik);
        Console.WriteLine($"{balik.TurAdi} tuzağa eklendi.");
    }

    public void VerimlilikHesapla()
    {
        Console.WriteLine($"Tuzağın yakaladığı balık sayısı: {Baliklar.Count}");
    }
}

// SuAltiMikrofonu
public class SuAltiMikrofonu
{
    public string CihazId { get; set; }
    public List<string> KayitDosyalari { get; set; }

    public SuAltiMikrofonu(string cihazId)
    {
        CihazId = cihazId;
        KayitDosyalari = new List<string>();
    }

    public void KayitBaslat()
    {
        Console.WriteLine("Kayıt başlatıldı.");
    }

    public void KayitDurdur()
    {
        Console.WriteLine("Kayıt durduruldu.");
    }

    public void KayitAnalizEt()
    {
        Console.WriteLine("Ses kaydı analiz ediliyor...");
    }
}

// Test Program
public class Program
{
    public static void Main(string[] args)
    {
        // Balık örneği
        Balik balik = new Balik("Alabalık", 2, 30.5, 1.2, "Tatlı Su", "Etçil");
        balik.BilgiGoster();
        balik.SesCikar();

        // Tuzak örneği
        Tuzak tuzak = new Tuzak("Torul Barajı - Kuzey", DateTime.Now);
        tuzak.BalikEkle(balik);
        tuzak.VerimlilikHesapla();

        // Su Altı Mikrofonu örneği
        SuAltiMikrofonu mikrofon = new SuAltiMikrofonu("Mikrofon-1");
        mikrofon.KayitBaslat();
        mikrofon.KayitDurdur();

        // Veri Yönetimi örneği
        VeriYonetimi veriYonetimi = new VeriYonetimi();
        veriYonetimi.VeriEkle("Yeni balık türü gözlemi");
        veriYonetimi.VeriAnalizEt();

        // Ekip Üyesi örneği
        EkipUyesi uyesi = new EkipUyesi("Eda Akkuş", "Biyolog");
        uyesi.GorevEkle("Balık davranışlarını analiz et");
        uyesi.GorevListele();
    }
}
