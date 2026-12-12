-- ============================================================================
-- VERİTABANI I DERSİ PROJE ÖDEVİ
-- Proje: KargoTakipDB
-- 2. Başlangıç Örnek Verilerinin Eklenmesi (Seed Data)
-- ============================================================================

USE KargoTakipDB;
GO

-- 1. Şubeler (6 Şube)
INSERT INTO Subeler (SubeKodu, SubeAdi, Il, Ilce, Telefon, AktifMi) VALUES
('IST-KDK-01', N'Kadıköy Merkez Şubesi',    N'İstanbul', N'Kadıköy',   '02165550101', 1),
('IST-IKT-02', N'İkitelli Aktarma Merkezi', N'İstanbul', N'Başakşehir','02125550202', 1),
('ANK-CNK-01', N'Çankaya Şubesi',           N'Ankara',   N'Çankaya',   '03125550303', 1),
('IZM-BRN-01', N'Bornova Şubesi',           N'İzmir',    N'Bornova',   '02325550404', 1),
('ANT-MRT-01', N'Muratpaşa Şubesi',         N'Antalya',  N'Muratpaşa', '02425550505', 1),
('TRB-ORT-01', N'Ortahisar Şubesi',         N'Trabzon',  N'Ortahisar', '04625550606', 1);
GO

-- 2. Araçlar (7 Araç)
INSERT INTO Araclar (SubeID, Plaka, AracTipi, KapasiteKg, ModelYili) VALUES
(1, '34 KRG 101', N'Panelvan',   1450.00, 2023),
(1, '34 KRG 102', N'Motosiklet',  180.00, 2024),
(2, '34 KRG 205', N'Tır',       12000.00, 2022),
(3, '06 KRG 301', N'Kamyonet',   3500.00, 2021),
(4, '35 KRG 401', N'Panelvan',   1600.00, 2023),
(5, '07 KRG 501', N'Kamyonet',   3200.00, 2020),
(6, '61 KRG 601', N'Panelvan',   1500.00, 2024);
GO

-- 3. Kuryeler (7 Kurye - 1 tanesi araçsız/yaya dağıtım)
INSERT INTO Kuryeler (SubeID, AracID, SicilNo, Ad, Soyad, Telefon, Maas, IseGirisTarihi) VALUES
(1, 1,    'KRY-101', N'Emre',   N'Kaya',     '05321112233', 29500.00, '2022-03-15'),
(1, 2,    'KRY-102', N'Burak',  N'Demir',    '05332223344', 26800.00, '2023-06-01'),
(2, 3,    'KRY-201', N'Hasan',  N'Çelik',    '05343334455', 34500.00, '2020-09-10'),
(3, 4,    'KRY-301', N'Mert',   N'Şahin',    '05354445566', 28400.00, '2022-11-20'),
(4, 5,    'KRY-401', N'Selin',  N'Arslan',   '05365556677', 27900.00, '2023-02-14'),
(5, 6,    'KRY-501', N'Onur',   N'Yıldız',   '05376667788', 27200.00, '2024-01-08'),
(6, NULL, 'KRY-601', N'Kaan',   N'Koç',      '05387778899', 24500.00, '2025-04-01');
GO

-- 4. Müşteriler (10 Müşteri)
INSERT INTO Musteriler (Ad, Soyad, MusteriTipi, Eposta, Telefon, Il, Adres, KayitTarihi) VALUES
(N'Ahmet',   N'Yılmaz',     N'Bireysel', 'Ahmet.Yilmaz@gmail.com',        '05411001122', N'İstanbul', N'Caferağa Mah. Moda Cad. No:14 Kadıköy',      '2024-01-12'),
(N'Zeynep',  N'Aydın',      N'Bireysel', 'zeynep.aydin@hotmail.com',      '05422002233', N'Ankara',   N'Bahçelievler 7. Cad. No:42 Çankaya',        '2024-03-22'),
(N'Tekno',   N'Market A.Ş.',N'Kurumsal', 'Siparis@TeknoMarket.com.tr',    '02124448800', N'İstanbul', N'İkitelli OSB Mah. 12. Sok. No:8 Başakşehir','2023-11-05'),
(N'Elif',    N'Demirtaş',   N'Bireysel', 'elif.demirtas@outlook.com',     '05433003344', N'İzmir',    N'Kazımdirik Mah. 296. Sok. No:5 Bornova',    '2024-06-18'),
(N'Ege',     N'Kitap Ltd.', N'Kurumsal', 'destek@egekitap.com',           '02324449911', N'İzmir',    N'Erzene Mah. Ankara Cad. No:110 Bornova',    '2024-02-09'),
(N'Murat',   N'Öztürk',     N'Bireysel', 'murat.ozturk@gmail.com',        '05444004455', N'Antalya',  N'Fener Mah. Lara Cad. No:65 Muratpaşa',      '2025-01-15'),
(N'Ayşe',    N'Karahan',    N'Bireysel', 'ayse.karahan@yahoo.com',        '05455005566', N'Trabzon',  N'Atatürk Alanı Cad. No:23 Ortahisar',        '2025-03-10'),
(N'Anadolu', N'Medikal',    N'Kurumsal', 'Lojistik@AnadoluMedikal.com',   '03124447722', N'Ankara',   N'Kızılay Mah. Gazi Mustafa Kemal Blv. No:30','2024-08-25'),
(N'Can',     N'Polat',      N'Bireysel', 'can.polat@gmail.com',           '05466006677', N'İstanbul', N'Fenerbahçe Mah. Bağdat Cad. No:88 Kadıköy', '2025-07-03'),
(N'Deniz',   N'Aksoy',      N'Bireysel', 'deniz.aksoy@icloud.com',        '05477007788', N'Antalya',  N'Şirinyalı Mah. İsmet Gökşen Cad. No:19',    '2026-02-14');
GO

-- 5. Kargolar (12 Kargo)
INSERT INTO Kargolar (
    TakipNo, GondericiID, AliciID, CikisSubeID, VarisSubeID,
    GonderiTipi, AgirlikKg, Desi, MesafeKm,
    GonderimTarihi, TahminiTeslimTarihi, TeslimTarihi, GuncelDurum
) VALUES
('KRG-2026-1001', 3, 2, 2, 3, N'Standart',     4.50,  6.20, 450,  '2026-10-05 09:30:00', '2026-10-07', '2026-10-07 14:20:00', N'Teslim Edildi'),
('KRG-2026-1002', 5, 1, 4, 1, N'Standart',     2.80,  4.00, 480,  '2026-10-12 11:15:00', '2026-10-14', '2026-10-14 16:05:00', N'Teslim Edildi'),
('KRG-2026-1003', 8, 6, 3, 5, N'Soğuk Zincir',12.40, 18.50, 540,  '2026-10-18 08:45:00', '2026-10-19', '2026-10-19 11:30:00', N'Teslim Edildi'),
('KRG-2026-1004', 1, 4, 1, 4, N'Kırılabilir',  7.25, 11.30, 480,  '2026-10-25 14:10:00', '2026-10-27', '2026-10-28 10:15:00', N'Teslim Edildi'),
('KRG-2026-1005', 3, 7, 2, 6, N'Ekspres',     15.60, 22.40, 1070, '2026-11-02 10:00:00', '2026-11-04', '2026-11-04 13:45:00', N'Teslim Edildi'),
('KRG-2026-1006', 9, 2, 1, 3, N'Standart',     1.25,  2.10, 455,  '2026-11-06 15:20:00', '2026-11-08', '2026-11-08 17:10:00', N'Teslim Edildi'),
('KRG-2026-1007', 4, 10,4, 5, N'Kırılabilir',  9.80, 14.00, 460,  '2026-11-11 13:00:00', '2026-11-13', '2026-11-13 15:50:00', N'Teslim Edildi'),
('KRG-2026-1008', 3, 9, 2, 1, N'Ekspres',      3.40,  5.00, 32,   '2026-11-22 16:40:00', '2026-11-25', NULL,                  N'Dağıtımda'),
('KRG-2026-1009', 8, 7, 3, 6, N'Soğuk Zincir',24.00, 30.50, 790,  '2026-11-23 09:10:00', '2026-11-26', NULL,                  N'Transferde'),
('KRG-2026-1010', 5, 6, 4, 5, N'Standart',     6.10,  8.40, 460,  '2026-11-24 10:25:00', '2026-11-27', NULL,                  N'Kabul Edildi'),
('KRG-2026-1011', 6, 1, 5, 1, N'Standart',    18.75, 25.00, 725,  '2026-11-19 12:00:00', '2026-11-21', NULL,                  N'İade'),
('KRG-2026-1012', 1, 3, 1, 2, N'Ekspres',     42.80, 52.00, 35,   '2026-11-24 17:05:00', '2026-11-25', NULL,                  N'Dağıtımda');
GO

-- 6. Kargo Hareketleri (18 Hareket Kaydı)
INSERT INTO KargoHareketleri (KargoID, SubeID, KuryeID, IslemDurumu, IslemTarihi, Aciklama) VALUES
(1, 2, NULL, N'Kabul Edildi',   '2026-10-05 09:30:00', N'İkitelli şubede teslim alındı.'),
(1, 3, 4,    N'Dağıtımda',      '2026-10-07 09:00:00', N'Çankaya dağıtım aracına yüklendi.'),
(1, 3, 4,    N'Teslim Edildi',  '2026-10-07 14:20:00', N'Alıcı Zeynep Aydın teslim aldı.'),
(2, 4, NULL, N'Kabul Edildi',   '2026-10-12 11:15:00', N'Bornova şube girişi yapıldı.'),
(2, 1, 1,    N'Teslim Edildi',  '2026-10-14 16:05:00', N'Kadıköy adresine teslim edildi.'),
(3, 3, NULL, N'Kabul Edildi',   '2026-10-18 08:45:00', N'Soğuk zincir kabini kontrol edildi.'),
(3, 5, 6,    N'Teslim Edildi',  '2026-10-19 11:30:00', N'Alıcıya soğutuculu araçla teslim.'),
(4, 1, NULL, N'Kabul Edildi',   '2026-10-25 14:10:00', N'Kırılabilir etiket yapıştırıldı.'),
(4, 4, 5,    N'Teslim Edildi',  '2026-10-28 10:15:00', NULL),
(5, 2, 3,    N'Transferde',     '2026-11-02 20:00:00', N'Karadeniz hattı tırına yüklendi.'),
(5, 6, 7,    N'Teslim Edildi',  '2026-11-04 13:45:00', N'Yaya kurye ile imza karşılığı teslim.'),
(8, 2, NULL, N'Kabul Edildi',   '2026-11-22 16:40:00', NULL),
(8, 1, 2,    N'Dağıtımda',      '2026-11-25 08:30:00', N'Motosikletli kurye dağıtımda.'),
(9, 3, NULL, N'Kabul Edildi',   '2026-11-23 09:10:00', N'Özel ısı sensörlü paket.'),
(9, 2, 3,    N'Transferde',     '2026-11-24 22:15:00', N'Aktarma merkezinden çıkış yaptı.'),
(10,4, NULL, N'Kabul Edildi',   '2026-11-24 10:25:00', N'Bornova şubesinde araç bekliyor.'),
(11,5, 6,    N'İade',           '2026-11-22 15:00:00', N'Alıcı adreste bulunamadı, iade süreci başlatıldı.'),
(12,1, 1,    N'Dağıtımda',      '2026-11-25 09:00:00', N'Panelvan ile kurumsal teslimata çıktı.');
GO

-- 7. Ödemeler (12 Kargo için 12 Ödeme - 1:1 İlişki)
INSERT INTO Odemeler (KargoID, OdemeTuru, OdemeYontemi, TabanUcret, IndirimTutari, KdvOrani, ToplamTutar, OdemeTarihi) VALUES
(1,  N'Kurumsal Cari',      N'Havale/EFT',  180.00, 20.00, 20.00, 192.00, '2026-10-05 09:32:00'),
(2,  N'Kurumsal Cari',      N'Havale/EFT',  140.00, 15.00, 20.00, 150.00, '2026-10-12 11:18:00'),
(3,  N'Kurumsal Cari',      N'Havale/EFT',  420.00, 40.00, 20.00, 456.00, '2026-10-18 08:50:00'),
(4,  N'Gönderici Ödemeli',  N'Kredi Kartı', 240.00,  0.00, 20.00, 288.00, '2026-10-25 14:12:00'),
(5,  N'Kurumsal Cari',      N'Havale/EFT',  520.00, 50.00, 20.00, 564.00, '2026-11-02 10:05:00'),
(6,  N'Gönderici Ödemeli',  N'Nakit',       110.00,  0.00, 20.00, 132.00, '2026-11-06 15:25:00'),
(7,  N'Alıcı Ödemeli',      N'Kredi Kartı', 275.00, 10.00, 20.00, 318.00, '2026-11-11 13:05:00'),
(8,  N'Kurumsal Cari',      N'Havale/EFT',  165.00, 15.00, 20.00, 180.00, '2026-11-22 16:42:00'),
(9,  N'Kurumsal Cari',      N'Havale/EFT',  650.00, 50.00, 20.00, 720.00, '2026-11-23 09:12:00'),
(10, N'Alıcı Ödemeli',      N'Nakit',       210.00,  0.00, 20.00, 252.00, '2026-11-24 10:28:00'),
(11, N'Gönderici Ödemeli',  N'Kredi Kartı', 350.00,  0.00, 20.00, 420.00, '2026-11-19 12:03:00'),
(12, N'Alıcı Ödemeli',      N'Kredi Kartı', 490.00, 30.00, 20.00, 552.00, '2026-11-24 17:08:00');
GO
