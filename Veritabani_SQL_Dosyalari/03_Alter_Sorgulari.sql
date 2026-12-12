USE KargoTakipDB;
GO

-- 1. ALTER: Subeler tablosuna SubeEposta sütunu ekleme
ALTER TABLE Subeler ADD SubeEposta VARCHAR(80);
GO

-- 2. ALTER: SubeEposta sütununun karakter uzunluğunu artırma
ALTER TABLE Subeler ALTER COLUMN SubeEposta VARCHAR(120);
GO

-- 3. ALTER: SubeEposta sütununa varsayılan değer (DEFAULT) ekleme
ALTER TABLE Subeler ADD CONSTRAINT DF_SubeEposta DEFAULT 'sube@kargo.com' FOR SubeEposta;
GO

-- 4. ALTER: Araclar tablosuna geçici Notlar sütunu ekleme
ALTER TABLE Araclar ADD Notlar VARCHAR(100);
GO

-- 5. ALTER: Araclar tablosundaki ModelYili için kontrol kısıtı (CHECK) ekleme
ALTER TABLE Araclar ADD CONSTRAINT CK_AracYil CHECK (ModelYili <= 2030);
GO

-- 6. ALTER: Subeler tablosundaki Telefon sütununa tekil (UNIQUE) kısıt ekleme
ALTER TABLE Subeler ADD CONSTRAINT UQ_SubeTel UNIQUE (Telefon);
GO

-- 7. ALTER: Deneme amaçlı eklenen CK_AracYil kısıtını kaldırma
ALTER TABLE Araclar DROP CONSTRAINT CK_AracYil;
GO

-- 8. ALTER: Geçici eklenen Notlar sütununu tablo yapısını bozmadan silme
ALTER TABLE Araclar DROP COLUMN Notlar;
GO
