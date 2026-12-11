# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

**Ad Soyad:** Melike Keke  
**Öğrenci Numarası:** [250541003]
**Ders:** YMH 219 - Nesne Tabanlı Programlama  

C# Windows Forms kullanılarak geliştirilmiş, MyMemory API tabanlı çok dilli sözlük ve çeviri uygulaması.

## Özellikler
- **Çoklu Dil Desteği:** Türkçe (`tr`), İngilizce (`en`), Almanca (`de`), Fransızca (`fr`) ve İspanyolca (`es`) dilleri arasında çeviri yapma.
- **Asenkron API Çevirisi:** `HttpClient`, `async`/`await` ve `System.Text.Json` kullanarak arayüzü dondurmadan çeviri alma ve en yüksek eşleşme puanına göre sonucu gösterme.
- **Servis Katmanı Ayrımı:** Çeviri ve JSON çözümleme işlemlerini ayrı bir `CeviriServisi` sınıfında yönetme.
- **Hata ve Girdi Kontrolü:** Boş metin, aynı dil seçimi, 500 bayt sınırı, bağlantı hatası ve zaman aşımı durumlarında kullanıcıyı bilgilendirme.

## Kullanım
1. Projeyi Visual Studio ile açın ve çalıştırın.
2. Üstteki açılır listelerden kaynak ve hedef dili seçip metin kutusuna çevrilecek ifadeyi yazın.
3. **Çevir** butonuna tıklayarak çeviri sonucunu alttaki kutuda, işlem durumunu ise en alttaki bilgi satırında görüntüleyin.
4. İnternet bağlantısı olmadığında veya metin sınırı aşıldığında ekranda beliren uyarı mesajını inceleyin.
## Ekran Görüntüleri

### 1. Başarılı Çeviri Ekranı
![Ekran Görüntüsü 1](basarili-ceviri.png)

### 2. Bağlantı Hatası Ekranı
![Ekran Görüntüsü 2](hata-durumu.png)

## Bilinen Sınırlamalar
- Ücretsiz MyMemory API kullanımı nedeniyle tek seferde en fazla 500 bayt (UTF-8) uzunluğunda metin çevrilebilir.
- Uygulama çevrimiçi çalıştığı için internet bağlantısı gerektirir.
