USE KargoTakipDB;
GO

-- ==================== A. KARAKTER FONKSİYONLARI (10 Adet) ====================

-- 1. UPPER: Şube adlarını ve illeri büyük harfe çevirme
SELECT SubeKodu, UPPER(SubeAdi) AS BuyukSubeAdi, UPPER(Il) AS BuyukIl
FROM Subeler;
GO

-- 2. LOWER: Müşteri e-postalarını küçük harfe çevirme
SELECT Ad, Soyad, LOWER(Eposta) AS KucukEposta
FROM Musteriler;
GO

-- 3. LEN: Müşteri adreslerinin karakter uzunluğunu bulma
SELECT MusteriID, Ad, Soyad, LEN(Adres) AS AdresUzunlugu
FROM Musteriler;
GO

-- 4. LEFT: Araç plakalarının solundan ilk 2 karakteri (il kodunu) alma
SELECT Plaka, LEFT(Plaka, 2) AS IlKodu, AracTipi
FROM Araclar;
GO

-- 5. RIGHT: Kurye telefonlarının son 4 hanesini alma
SELECT SicilNo, Ad, Soyad, '*******' + RIGHT(Telefon, 4) AS GizliTelefon
FROM Kuryeler;
GO

-- 6. SUBSTRING: Takip numarasından yıl bilgisini alma
SELECT TakipNo, SUBSTRING(TakipNo, 5, 4) AS Yil, SUBSTRING(TakipNo, 10, 4) AS SiraNo
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 7. CHARINDEX: E-posta adresindeki '@' işaretinin yerini bulma
SELECT Eposta, CHARINDEX('@', Eposta) AS EtYeri
FROM Musteriler
WHERE MusteriID <= 6;
GO

-- 8. REPLACE: Takip numarasındaki '-' yerine '/' koyma
SELECT TakipNo, REPLACE(TakipNo, '-', '/') AS YeniKod
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 9. LTRIM / RTRIM: Metin başındaki ve sonundaki boşlukları temizleme
SELECT SubeKodu, LTRIM(RTRIM('  ' + SubeAdi + '  ')) AS TemizAd
FROM Subeler;
GO

-- 10. CONCAT: Kurye sicil no, ad ve soyadı birleştirme
SELECT KuryeID, CONCAT(SicilNo, ' - ', Ad, ' ', Soyad) AS KuryeBilgi
FROM Kuryeler;
GO

-- ==================== B. SAYISAL FONKSİYONLAR (10 Adet) ====================

-- 1. ROUND: KDV dahil ücreti 2 ondalık basamağa yuvarlama
SELECT OdemeID, TabanUcret, ROUND(TabanUcret * 1.20, 2) AS KDVliUcret
FROM Odemeler
WHERE OdemeID <= 6;
GO

-- 2. CEILING: Kargo ağırlığını yukarı tam sayıya yuvarlama
SELECT TakipNo, AgirlikKg, CEILING(AgirlikKg) AS UstTamKg
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 3. FLOOR: Desi değerini aşağı tam sayıya yuvarlama
SELECT TakipNo, Desi, FLOOR(Desi) AS AltTamDesi
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 4. ABS: Kargo ağırlığının 10 kg'dan farkının mutlak değeri
SELECT TakipNo, AgirlikKg, ABS(AgirlikKg - 10) AS OnKgFarki
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 5. POWER: Yıllık %15 zamla 2 yıl sonraki ücreti hesaplama
SELECT OdemeID, ToplamTutar, ROUND(ToplamTutar * POWER(1.15, 2), 2) AS IkiYilSonra
FROM Odemeler
WHERE OdemeID <= 6;
GO

-- 6. SQRT: Araç kapasitesinin karekökünü bulma
SELECT Plaka, KapasiteKg, ROUND(SQRT(KapasiteKg), 2) AS Karekok
FROM Araclar;
GO

-- 7. SQUARE: Kargo ağırlığının karesini alma
SELECT TakipNo, AgirlikKg, SQUARE(AgirlikKg) AS AgirlikKaresi
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 8. SIGN: Ödeme tutarının 300 TL'den büyük/küçük işaretini bulma (-1, 0, 1)
SELECT OdemeID, ToplamTutar, SIGN(ToplamTutar - 300) AS DurumIsareti
FROM Odemeler
WHERE OdemeID <= 8;
GO

-- 9. PI: Pi sayısı ile örnek alan hesaplama
SELECT TakipNo, Desi, ROUND(PI() * (Desi / 2), 2) AS OrnekAlan
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 10. RAND: 0-100 arası rastgele sayı üretme
SELECT ROUND(RAND() * 100, 0) AS RastgeleSayi;
GO

-- ==================== C. TARİH-ZAMAN VE DÖNÜŞÜM FONKSİYONLARI (10 Adet) ====================

-- 1. GETDATE: Güncel sistem tarihini getirme
SELECT TakipNo, TahminiTeslimTarihi, GETDATE() AS Bugun
FROM Kargolar
WHERE TeslimTarihi IS NULL;
GO

-- 2. YEAR: Kuryelerin işe giriş yılını alma
SELECT SicilNo, Ad, Soyad, YEAR(IseGirisTarihi) AS GirisYili
FROM Kuryeler;
GO

-- 3. MONTH: Kargoların gönderildiği ayı bulma
SELECT TakipNo, GonderimTarihi, MONTH(GonderimTarihi) AS GonderimAyi
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 4. DAY: Ödemelerin yapıldığı günü bulma
SELECT OdemeID, OdemeTarihi, DAY(OdemeTarihi) AS OdemeGunu
FROM Odemeler
WHERE OdemeID <= 6;
GO

-- 5. DATEDIFF: Kargoların kaç günde teslim edildiğini hesaplama
SELECT TakipNo, GonderimTarihi, TeslimTarihi,
       DATEDIFF(DAY, GonderimTarihi, TeslimTarihi) AS TeslimGunu
FROM Kargolar
WHERE TeslimTarihi IS NOT NULL;
GO

-- 6. DATEADD: Gönderim tarihine 3 gün ekleyerek hedef tarih bulma
SELECT TakipNo, GonderimTarihi, DATEADD(DAY, 3, GonderimTarihi) AS UcGunSonra
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 7. EOMONTH: Ödeme tarihinin bulunduğu ayın son gününü bulma
SELECT OdemeID, OdemeTarihi, EOMONTH(OdemeTarihi) AS AySonu
FROM Odemeler
WHERE OdemeID <= 6;
GO

-- 8. CAST: Ağırlık ve mesafe değerlerini metne çevirme
SELECT TakipNo, CAST(AgirlikKg AS VARCHAR(10)) + ' kg - ' + CAST(MesafeKm AS VARCHAR(10)) + ' km' AS Ozet
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 9. CONVERT: Tarihi Türkiye formatına (gg.aa.yyyy) çevirme
SELECT TakipNo, CONVERT(VARCHAR(10), GonderimTarihi, 104) AS TarihTr
FROM Kargolar
WHERE KargoID <= 6;
GO

-- 10. FORMAT: Ödeme tarihini ve tutarını biçimlendirme
SELECT OdemeID, FORMAT(OdemeTarihi, 'dd.MM.yyyy HH:mm') AS TarihSaat,
       FORMAT(ToplamTutar, 'N2') + ' TL' AS Tutar
FROM Odemeler
WHERE OdemeID <= 6;
GO
