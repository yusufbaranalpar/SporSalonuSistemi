namespace SporSalonuSistemi
{
    public enum UyelikDurumu
    {
        Aktif,
        Dondurulmus,
        SuresiDolmus
    }
    public struct VucutOlcusu
    {
        public double BoyCm { get; set; }
        public double KiloKg { get; set; }
        public VucutOlcusu(double boycm, double kilokg)
        {
            BoyCm = boycm;
            KiloKg = kilokg;
        }
    }
    public static class FitnessHesaplayici
    {
        public static int ToplamUyeSayisi = 0;
        public static double BmiHesapla(VucutOlcusu Olcu)
        {
            if (Olcu.BoyCm <= 0) return 0;
            double boyMetre = Olcu.BoyCm / 100.0;
            double bmi = (Olcu.KiloKg / (boyMetre * boyMetre));
            return bmi;
        }
        public static string BmiDurumuGetir(double bmi)
        {
            if (bmi < 18.5) return "Zayıf";
            if (bmi < 25) return "Normal";
            if (bmi < 30) return "Fazla Kilolu";
            return "Obezite Sınıfı";
        }
    }
    public class Uye
    {
        public int UyeId { get; set; }
        public string AdSoyad { get; set; }
        public VucutOlcusu Olcu { get; set; }
        public UyelikDurumu Durum { get; set; }
        private double _temelAylikUcret;
        public double TemelAylikUcret
        {
            get
            {
                return _temelAylikUcret;
            }
            set
            {
                if (value > 0)
                {
                    _temelAylikUcret = value;
                }
                else
                {
                    Console.WriteLine("Ücret 0 veya negatif olamaz!");
                    _temelAylikUcret = 0;
                }
            }
        }
        public Uye(int id, string adSoyad, VucutOlcusu olcu, double aylikUcret)
        {
            UyeId = id;
            AdSoyad = adSoyad;
            Olcu = olcu;
            TemelAylikUcret = aylikUcret;
            FitnessHesaplayici.ToplamUyeSayisi++;
            Durum = UyelikDurumu.Aktif;
        }
        public virtual double AylikAidatHesapla()
        {
            return TemelAylikUcret;
        }

    }
    public class StandartUye : Uye
    {
        public bool DolapKullanimHakki { get; set; }
        public StandartUye(int id, string adSoyad, VucutOlcusu olcu, double aylikUcret, bool dolapHakki) : base(id, adSoyad, olcu, aylikUcret)
        {
            DolapKullanimHakki = dolapHakki;
        }
    }
    public class VipUye : Uye
    {
        public string OzelAntrenorAdi { get; set; }
        public double OzelHocaUcreti { get; set; }
        public VipUye(int id, string adSoyad, VucutOlcusu olcu, double aylikUcret, string antrenorAdi, double hocaUcreti) : base(id, adSoyad, olcu, aylikUcret)
        {
            OzelAntrenorAdi = antrenorAdi;
            OzelHocaUcreti = hocaUcreti;
        }
        public override double AylikAidatHesapla()
        {
            return base.AylikAidatHesapla() + OzelHocaUcreti;
        }
    }
}
