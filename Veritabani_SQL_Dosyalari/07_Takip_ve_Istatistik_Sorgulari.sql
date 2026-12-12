USE KargoTakipDB;
GO

-- ============================================================================
-- 1. DİNAMİK TAKİP NUMARASI FORMATI VE SORGULAMA (Şema Değişikliği Yok)
-- ============================================================================

-- 1A. Mevcut TakipNo ve KargoID'den dinamik KRG-YYYY-00012 formatı üretme
SELECT
    k.KargoID,
    k.TakipNo AS KayitliTakipNo,
    'KRG-' + CAST(YEAR(k.GonderimTarihi) AS VARCHAR(4)) + '-' + RIGHT('00000' + CAST(k.KargoID AS VARCHAR(10)), 5) AS DinamikTakipKodu,
    g.Ad + ' ' + g.Soyad AS Gonderici,
    a.Ad + ' ' + a.Soyad AS Alici,
    k.GuncelDurum
FROM Kargolar k
INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID
INNER JOIN Musteriler a ON k.AliciID = a.MusteriID
ORDER BY k.KargoID ASC;
GO

-- 1B. Takip No veya Kargo ID ile arama (Örnek: N'KRG-2026-00012', N'12' veya N'KRG-2026-1012')
DECLARE @Arama NVARCHAR(50) = N'KRG-2026-00012';
DECLARE @AyristirilanId INT = TRY_CAST(PARSENAME(REPLACE(REPLACE(@Arama, '.', ''), '-', '.'), 1) AS INT);

SELECT
    k.KargoID,
    k.TakipNo,
    'KRG-' + CAST(YEAR(k.GonderimTarihi) AS VARCHAR(4)) + '-' + RIGHT('00000' + CAST(k.KargoID AS VARCHAR(10)), 5) AS SistemKodu,
    g.Ad + ' ' + g.Soyad AS Gonderici,
    a.Ad + ' ' + a.Soyad AS Alici,
    k.GuncelDurum,
    ISNULL(s.SubeAdi, N'-') AS Sube,
    ISNULL(kr.Ad + ' ' + kr.Soyad, CASE WHEN h.HareketID IS NULL THEN N'-' ELSE N'Şube İşlemi' END) AS Kurye,
    ISNULL(h.IslemDurumu, N'Hareket Yok') AS IslemDurumu,
    h.IslemTarihi,
    ISNULL(h.Aciklama, N'Henüz hareket kaydı girilmedi') AS Aciklama
FROM Kargolar k
INNER JOIN Musteriler g ON k.GondericiID = g.MusteriID
INNER JOIN Musteriler a ON k.AliciID = a.MusteriID
LEFT JOIN KargoHareketleri h ON k.KargoID = h.KargoID
LEFT JOIN Subeler s ON h.SubeID = s.SubeID
LEFT JOIN Kuryeler kr ON h.KuryeID = kr.KuryeID
WHERE k.KargoID = (
    SELECT TOP 1 k2.KargoID
    FROM Kargolar k2
    WHERE UPPER(k2.TakipNo) = UPPER(@Arama)
       OR (@AyristirilanId IS NOT NULL AND k2.KargoID = @AyristirilanId)
    ORDER BY CASE WHEN UPPER(k2.TakipNo) = UPPER(@Arama) THEN 0 ELSE 1 END
)
ORDER BY h.IslemTarihi ASC, h.HareketID ASC;
GO

-- ============================================================================
-- 2. İSTATİSTİKLER (DASHBOARD) SORGULARI (Sadece SELECT)
-- ============================================================================

-- 2A. Toplam, Yolda/Dağıtımda ve Teslim Edilen Kargo Sayıları
SELECT
    COUNT(*) AS ToplamKargo,
    ISNULL(SUM(CASE WHEN GuncelDurum IN (N'Transferde', N'Dağıtımda') THEN 1 ELSE 0 END), 0) AS YoldaDagitimaCikan,
    ISNULL(SUM(CASE WHEN GuncelDurum = N'Transferde' THEN 1 ELSE 0 END), 0) AS TransferdeSayisi,
    ISNULL(SUM(CASE WHEN GuncelDurum = N'Dağıtımda' THEN 1 ELSE 0 END), 0) AS DagitimdaSayisi,
    ISNULL(SUM(CASE WHEN GuncelDurum = N'Kabul Edildi' THEN 1 ELSE 0 END), 0) AS KabulSayisi,
    ISNULL(SUM(CASE WHEN GuncelDurum = N'Teslim Edildi' THEN 1 ELSE 0 END), 0) AS TeslimEdilen,
    ISNULL(SUM(CASE WHEN GuncelDurum = N'İade' THEN 1 ELSE 0 END), 0) AS IadeSayisi
FROM Kargolar;
GO

-- 2B. Toplam Müşteri Sayısı (Bireysel ve Kurumsal Kırılımıyla)
SELECT
    COUNT(*) AS ToplamMusteri,
    ISNULL(SUM(CASE WHEN MusteriTipi = N'Bireysel' THEN 1 ELSE 0 END), 0) AS BireyselSayisi,
    ISNULL(SUM(CASE WHEN MusteriTipi = N'Kurumsal' THEN 1 ELSE 0 END), 0) AS KurumsalSayisi
FROM Musteriler;
GO

-- 2C. Toplam Ciro
SELECT
    ISNULL(SUM(ToplamTutar), 0) AS ToplamCiro,
    COUNT(*) AS OdemeAdedi
FROM Odemeler;
GO

-- 2D. GROUP BY: En Çok Gönderim Yapılan İller
SELECT
    s.Il AS [İl],
    COUNT(k.KargoID) AS [Gönderim Sayısı],
    ISNULL(SUM(k.AgirlikKg), 0) AS [Toplam Ağırlık (Kg)]
FROM Kargolar k
INNER JOIN Subeler s ON k.CikisSubeID = s.SubeID
GROUP BY s.Il
ORDER BY [Gönderim Sayısı] DESC, s.Il ASC;
GO

-- 2E. GROUP BY: Şube Bazlı Kargo Sayıları
SELECT
    s.SubeKodu AS [Şube Kodu],
    s.SubeAdi AS [Şube Adı],
    s.Il AS [İl],
    COUNT(k.KargoID) AS [Çıkış Kargosu],
    (SELECT COUNT(*) FROM Kargolar k2 WHERE k2.VarisSubeID = s.SubeID) AS [Varış Kargosu]
FROM Subeler s
LEFT JOIN Kargolar k ON s.SubeID = k.CikisSubeID
GROUP BY s.SubeID, s.SubeKodu, s.SubeAdi, s.Il
ORDER BY [Çıkış Kargosu] DESC, [Varış Kargosu] DESC, s.SubeAdi ASC;
GO
