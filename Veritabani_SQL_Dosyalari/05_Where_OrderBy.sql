USE KargoTakipDB;
GO

-- 1. (=) Durumu Teslim Edildi olan kargoları gönderim tarihine göre azalan sıralama
SELECT TakipNo, GonderiTipi, AgirlikKg, GonderimTarihi, TeslimTarihi
FROM Kargolar
WHERE GuncelDurum = N'Teslim Edildi'
ORDER BY GonderimTarihi DESC;
GO

-- 2. (>) Ağırlığı 10 kg'dan büyük kargoları ağırlığına göre artan sıralama
SELECT TakipNo, GonderiTipi, AgirlikKg, Desi, GuncelDurum
FROM Kargolar
WHERE AgirlikKg > 10.00
ORDER BY AgirlikKg ASC;
GO

-- 3. (BETWEEN) Toplam tutarı 200 ile 500 TL arasındaki ödemeleri azalan sıralama
SELECT OdemeID, KargoID, OdemeTuru, OdemeYontemi, ToplamTutar
FROM Odemeler
WHERE ToplamTutar BETWEEN 200.00 AND 500.00
ORDER BY ToplamTutar DESC;
GO

-- 4. (IN) İstanbul, Ankara veya İzmir'deki şubeleri il ve şube adına göre sıralama
SELECT SubeKodu, SubeAdi, Il, Ilce, SubeEposta
FROM Subeler
WHERE Il IN (N'İstanbul', N'Ankara', N'İzmir')
ORDER BY Il ASC, SubeAdi ASC;
GO

-- 5. (<>) Gönderi tipi Standart olmayan kargoları mesafeye göre azalan sıralama
SELECT TakipNo, GonderiTipi, MesafeKm, AgirlikKg, GuncelDurum
FROM Kargolar
WHERE GonderiTipi <> N'Standart'
ORDER BY MesafeKm DESC;
GO

-- 6. (LIKE) E-posta adresi gmail.com ile biten müşterileri ada göre sıralama
SELECT MusteriID, Ad, Soyad, Eposta, Il
FROM Musteriler
WHERE Eposta LIKE '%@gmail.com'
ORDER BY Ad ASC;
GO

-- 7. (AND) Kurumsal ve İstanbul ilindeki müşterileri kayıt tarihine göre sıralama
SELECT MusteriID, Ad, Soyad, MusteriTipi, Il, KayitTarihi
FROM Musteriler
WHERE MusteriTipi = N'Kurumsal' AND Il = N'İstanbul'
ORDER BY KayitTarihi DESC;
GO

-- 8. (OR) Tır olan veya kapasitesi 3000 kg ve üzeri olan araçları sıralama
SELECT Plaka, AracTipi, KapasiteKg, ModelYili
FROM Araclar
WHERE AracTipi = N'Tır' OR KapasiteKg >= 3000.00
ORDER BY KapasiteKg DESC;
GO

-- 9. (IS NULL) Henüz teslim edilmemiş kargoları tahmini teslim tarihine göre sıralama
SELECT TakipNo, GonderiTipi, GuncelDurum, GonderimTarihi, TahminiTeslimTarihi
FROM Kargolar
WHERE TeslimTarihi IS NULL
ORDER BY TahminiTeslimTarihi ASC;
GO

-- 10. (IS NOT NULL & >=) Aracı bulunan ve maaşı 28000 TL üzeri kuryeleri sıralama
SELECT SicilNo, Ad, Soyad, AracID, Maas, IseGirisTarihi
FROM Kuryeler
WHERE AracID IS NOT NULL AND Maas >= 28000.00
ORDER BY Maas DESC;
GO
