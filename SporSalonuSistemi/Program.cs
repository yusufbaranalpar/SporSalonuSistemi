namespace SporSalonuSistemi
{ 
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Uye> uyeler = new List<Uye>();
            
            while (true)
            {
                Console.WriteLine("1 - Yeni Standart Üye Ekle");
                Console.WriteLine("2 - Yeni VIP Üye Ekle");
                Console.WriteLine("3 - Tüm Üyeleri Listele");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();
                switch(secim)
                {
                    case "1":
                        {
                            Console.Write("Üye ID: ");
                            int id = int.Parse(Console.ReadLine());

                            Console.Write("Ad Soyad: ");
                            string adSoyad = Console.ReadLine();

                            Console.Write("Boy (cm): ");
                            double boy = double.Parse(Console.ReadLine());

                            Console.Write("Kilo (kg): ");
                            double kilo = double.Parse(Console.ReadLine());

                            Console.Write("Temel Aylık Ücret: ");
                            double ucret = double.Parse(Console.ReadLine());
                            Console.Write("Dolap kullanım hakkı var mı (e/h): ");
                            string cevap = Console.ReadLine();
                            bool dolapHakki = (cevap == "e" || cevap == "E");
                            uyeler.Add(new StandartUye(id, adSoyad, new VucutOlcusu(boy, kilo), ucret, dolapHakki));
                            Console.WriteLine("Standart üye başarıyla eklendi!");
                            break;

                        }
                    case "2":
                        {
                            Console.Write("Üye ID: ");
                            int id = int.Parse(Console.ReadLine());

                            Console.Write("Ad Soyad: ");
                            string adSoyad = Console.ReadLine();

                            Console.Write("Boy (cm): ");
                            double boy = double.Parse(Console.ReadLine());

                            Console.Write("Kilo (kg): ");
                            double kilo = double.Parse(Console.ReadLine());

                            Console.Write("Temel Aylık Ücret: ");
                            double ucret = double.Parse(Console.ReadLine());

                            Console.Write("Özel Antrenör Adı: ");
                            string antrenorAdi = Console.ReadLine();

                            Console.Write("Özel Hoca Ücreti: ");
                            double hocaUcreti = double.Parse(Console.ReadLine());

                            uyeler.Add(new VipUye(id, adSoyad, new VucutOlcusu(boy, kilo), ucret, antrenorAdi, hocaUcreti));
                            Console.WriteLine("VIP üye başarıyla eklendi!\n");
                            break;
                        }
                    case "3":
                        {
                            Console.WriteLine("Toplam Üye Sayısı: " + FitnessHesaplayici.ToplamUyeSayisi);
                            Console.WriteLine("-----------------------------------");
                            foreach (Uye u in uyeler)
                            {
                                double bmi = FitnessHesaplayici.BmiHesapla(u.Olcu);
                                string durum = FitnessHesaplayici.BmiDurumuGetir(bmi);

                                Console.WriteLine("Üye ID: " + u.UyeId);
                                Console.WriteLine("Üye adı ve soyadı: " + u.AdSoyad);

                                if (u is VipUye vip)
                                {
                                    Console.WriteLine("Üyelik Tipi: VIP (Özel Antrenör: " + vip.OzelAntrenorAdi + ")");
                                }
                                else if (u is StandartUye std)
                                {
                                    Console.WriteLine("Üyelik Tipi: Standart (Dolap Hakkı: " + (std.DolapKullanimHakki ? "Var" : "Yok") + ")");
                                }

                                Console.WriteLine("Üyelik Durumu: " + u.Durum);
                                Console.WriteLine($"Vücut kitle indeksi sonucu: {bmi:F2}");
                                Console.WriteLine("Sonuca göre durumu: " + durum);
                                Console.WriteLine("Aylık ödeyeceği tutar: " + u.AylikAidatHesapla() + " TL");
                                Console.WriteLine();
                            }
                            break;
                        }
                    case "0": return;
                    default: Console.WriteLine("Geçersiz seçim!"); break;
                }


            }
            
        }
    }
}
