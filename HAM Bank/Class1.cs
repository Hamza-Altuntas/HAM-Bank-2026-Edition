using System;
using System.Collections.Generic;
using System.Text;

// Müşteri bilgilerini tutmak için kullanılan sınıf

internal class BankKullanıcıları
{
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";

    public int Yas { get; set; }

    public DateTime DogumTarihi { get; set; }

    public string Tc { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Adres { get; set; } = "";

    public string KullanıcıAdı { get; set; } = "";
    public int GirişKodu { get; set; }

    // Kredi başvuru bilgilerini tutmak için kullanılan özellikler

    public decimal AylikGelir { get; set; }

    public bool KrediKullanildi { get; set; }

    public string KrediPaketi { get; set; } = "";

    public decimal KrediTutari { get; set; }

    public int KrediVadesi { get; set; }
}

