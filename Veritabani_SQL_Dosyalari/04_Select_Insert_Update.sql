USE KargoTakipDB;
GO

-- 1. SELECT: Tüm şubeleri listeleme
SELECT SubeKodu, SubeAdi, Il, Ilce, Telefon
FROM Subeler;
GO

-- 2. SELECT: Kargoları gönderici, alıcı ve şube adlarıyla birleştirerek listeleme
SELECT k.TakipNo, g.Ad + ' ' + g.Soyad AS Gonderici, a.Ad + ' ' + a.Soyad AS Alici,
       cs.SubeAdi AS CikisSube, vs.SubeAdi AS VarisSube, k.GuncelDurum
FROM Kargolar k
INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID
INNER JOIN Musteriler a ON k.AliciID = a.MusteriID
INNER JOIN Subeler cs ON k.CikisSubeID = cs.SubeID
INNER JOIN Subeler vs ON k.VarisSubeID = vs.SubeID;
GO

-- 3. SELECT: Kuryeleri şubeleri ve zimmetli araç plakaları ile listeleme (LEFT JOIN)
SELECT kr.SicilNo, kr.Ad, kr.Soyad, s.SubeAdi, ar.Plaka, kr.Maas
FROM Kuryeler kr
INNER JOIN Subeler s ON kr.SubeID = s.SubeID
LEFT JOIN Araclar ar ON kr.AracID = ar.AracID;
GO

-- 4. SELECT: Çıkış şubelerine göre toplam kargo sayısı ve toplam ağırlık
SELECT s.SubeAdi, COUNT(k.KargoID) AS KargoSayisi, SUM(k.AgirlikKg) AS ToplamAgirlik
FROM Kargolar k
INNER JOIN Subeler s ON k.CikisSubeID = s.SubeID
GROUP BY s.SubeAdi;
GO

-- 5. SELECT: Ödeme yöntemine göre işlem sayısı, toplam ciro ve ortalama tutar
SELECT OdemeYontemi, COUNT(*) AS IslemSayisi, SUM(ToplamTutar) AS ToplamTutar,
       CAST(AVG(ToplamTutar) AS DECIMAL(10,2)) AS OrtalamaTutar
FROM Odemeler
GROUP BY OdemeYontemi;
GO

-- 6. INSERT: Subeler tablosuna yeni şube (Bursa Nilüfer) ekleme
INSERT INTO Subeler (SubeKodu, SubeAdi, Il, Ilce, Telefon, AktifMi)
VALUES ('BUR-NLF-01', N'Nilüfer Şubesi', N'Bursa', N'Nilüfer', '02245550707', 1);
GO

-- 7. INSERT: Araclar tablosuna Bursa şubesine yeni araç ekleme
INSERT INTO Araclar (SubeID, Plaka, AracTipi, KapasiteKg, ModelYili)
VALUES (7, '16 KRG 701', N'Panelvan', 1550.00, 2025);
GO

-- 8. INSERT: Musteriler tablosuna yeni bir müşteri ekleme
INSERT INTO Musteriler (Ad, Soyad, MusteriTipi, Eposta, Telefon, Il, Adres, KayitTarihi)
VALUES (N'Uludağ', N'Tekstil A.Ş.', N'Kurumsal', 'sevkiyat@uludagtekstil.com', '02244446655', N'Bursa', N'DOSAB Mustafa Karaer Cad. No:18 Osmangazi', '2026-11-20');
GO

-- 9. INSERT: Kargolar tablosuna yeni bir kargo kaydı ekleme
INSERT INTO Kargolar (TakipNo, GondericiID, AliciID, CikisSubeID, VarisSubeID, GonderiTipi, AgirlikKg, Desi, MesafeKm, GonderimTarihi, TahminiTeslimTarihi, TeslimTarihi, GuncelDurum)
VALUES ('KRG-2026-1013', 3, 11, 2, 7, N'Ekspres', 8.50, 12.00, 155, '2026-11-25 10:00:00', '2026-11-26', NULL, N'Kabul Edildi');
GO

-- 10. INSERT: Yeni eklenen kargo için Odemeler tablosuna ödeme kaydı ekleme
INSERT INTO Odemeler (KargoID, OdemeTuru, OdemeYontemi, TabanUcret, IndirimTutari, KdvOrani, ToplamTutar, OdemeTarihi)
VALUES (13, N'Kurumsal Cari', N'Havale/EFT', 250.00, 0.00, 20.00, 300.00, '2026-11-25 10:05:00');
GO

-- 11. UPDATE: Müşteri Can Polat'ın telefon ve adresini güncelleme
UPDATE Musteriler
SET Telefon = '05469998877', Adres = N'Caddebostan Mah. İskele Sok. No:12 Kadıköy'
WHERE MusteriID = 9;
GO

-- 12. UPDATE: KRG-2026-1008 nolu kargonun durumunu Teslim Edildi yapma
UPDATE Kargolar
SET GuncelDurum = N'Teslim Edildi', TeslimTarihi = '2026-11-25 11:20:00'
WHERE TakipNo = 'KRG-2026-1008';
GO

-- 13. UPDATE: KRY-601 sicil numaralı kuryenin maaşına %12 zam yapma
UPDATE Kuryeler
SET Maas = Maas * 1.12
WHERE SicilNo = 'KRY-601';
GO

-- 14. UPDATE: 13 numaralı kargo ödemesine 25 TL indirim uygulayıp tutarı güncelleme
UPDATE Odemeler
SET IndirimTutari = 25.00, ToplamTutar = 270.00
WHERE KargoID = 13;
GO

-- 15. UPDATE: SubeEposta alanı boş (NULL) olan şubelere varsayılan e-posta atama
UPDATE Subeler
SET SubeEposta = 'merkez@kargo.com'
WHERE SubeEposta IS NULL;
GO
