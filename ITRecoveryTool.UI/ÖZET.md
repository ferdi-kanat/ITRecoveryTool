# IT Recovery Tool - Özellik Özeti

## Genel Bakış
IT Recovery Tool, Microsoft Teams ve Outlook uygulamalarının yaygın sorunlarını otomatik olarak çözen bir masaüstü yardımcı programıdır.

## Temel Özellikler

### 🔐 Güvenlik ve Yetkiler
- **Yönetici Yetkisi Kontrolü**: Uygulama başlangıcında otomatik yetki kontrolü
- Yetkisiz çalışma durumunda kullanıcıya bilgilendirme ve uygulama sonlandırma

### 👥 Kullanıcı Yönetimi
- Sistemdeki aktif kullanıcı profillerinin otomatik algılanması
- Dropdown menü ile kullanıcı seçimi
- Seçilen kullanıcıya özel onarım işlemleri

### 📋 Teams Onarım İşlemleri
1. **Süreç Sonlandırma**
   - Teams ve ilgili tüm işlemlerin kapatılması (ms-teams, Teams.exe, msedgewebview2)
   - Normal sonlandırma başarısızsa zorla kapatma (taskkill /F)
   - Dosya kilitlerinin açılması için bekleme süresi (5-8 saniye)

2. **Cache Temizleme**
   - New Teams Cache
   - Legacy Teams Cache ve AppData
   - WebView2 Teams Data
   - WebView2 Genel Cache
   - Teams GPU Cache
   - Teams Logs

3. **Yapılandırma Dosyaları**
   - settings.json
   - desktop-config.json
   - logs.txt

### 📧 Outlook Onarım İşlemleri
1. **Süreç Sonlandırma**
   - Outlook ve ilgili tüm işlemlerin kapatılması (olk, outlook, OfficeC2RClient, msedgewebview2)
   - Normal sonlandırma başarısızsa zorla kapatma (taskkill /F)
   - Dosya kilitlerinin açılması için bekleme süresi (5-8 saniye)

2. **Cache Temizleme**
   - **Classic Outlook:**
     - RoamCache
     - Forms Cache
     - Offline Address Books
     - Temp Files
     - Outlook Logs
   - **New Outlook:**
     - New Outlook Cache
     - New Outlook AppData
     - New Outlook WebView2 Cache
     - WebView2 General Cache
     - Outlook Temp Files
     - Outlook Logs

3. **Yapılandırma Dosyaları** (Sadece Classic)
   - Navigation Pane Settings (*.xml, *.dat)
   - outcmd.dat

4. **Mod Seçenekleri**
   - Classic Outlook: Safe Mode ile başlatma (/safe parametresi)
   - New Outlook: Standart başlatma

### ⚙️ Ek Seçenekler
- **Kimlik Bilgileri Temizleme**: Windows Credential Manager'dan kimlik bilgilerini temizleme
- **Ağ Sıfırlama**: DNS cache ve ağ ayarlarının sıfırlanması

### 🚫 İptal Mekanizması
- Uzun süren işlemlerin kullanıcı tarafından iptal edilebilmesi
- CancellationToken kullanarak güvenli iptal
- İptal durumunda işlem sonlandırma ve UI'ın eski haline getirilmesi

### 📝 Loglama Sistemi
- **Gerçek Zamanlı Log Görüntüleme**: UI üzerinde anlık log çıktısı
- **Dosya Bazlı Loglama**: `C:\ITRecoveryLogs` klasöründe günlük bazlı log dosyaları
- **Buffer Mekanizması**: 
  - 10 satırlık buffer
  - 5 saniyede bir otomatik flush
  - Thread-safe implementasyon
- **Log Seviyeleri**: Info, Warning, Error
- **Log Klasörü Açma**: Tek tıkla log klasörüne erişim

### 🛡️ Hata Yönetimi
- **Global Exception Handling**: Tüm yakalanmamış hataların loglanması
- **UI Thread Exception**: Form hataları için özel yönetim
- **AppDomain Exception**: Uygulama geneli istisna yönetimi
- Kullanıcıya anlaşılır hata mesajları ve log dosyası yönlendirmesi

### 🎨 Kullanıcı Arayüzü
- **Durum Yönetimi**: İşlem sırasında UI elementlerinin devre dışı bırakılması
- **İlerleme Göstergesi**: RichTextBox ile adım adım ilerleme takibi
- **Zaman Damgası**: Her log girişinde `[HH:mm:ss]` formatında zaman bilgisi
- **Otomatik Scroll**: Yeni log satırları için otomatik kaydırma

## Teknik Detaylar

### Asenkron İşlemler
- `async/await` kullanımı ile UI'ın donmaması
- Task-based operations
- CancellationToken desteği

### Performans Optimizasyonları
- StringBuilder kullanımı (4096 başlangıç kapasitesi)
- Log buffer mekanizması
- Timer bazlı otomatik flush

### .NET 8 ve C# 12 Özellikleri
- Modern null-safety (`?` operatörleri)
- Pattern matching
- Collection expressions
- Primary constructors (Service sınıflarında)