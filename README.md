# YMH219-ChatApp

TCP üzerinden çalışan, sunucu ve istemciden oluşan basit bir sohbet uygulaması (Windows Forms). Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevidir.

**Öğrenci:** EfeKaan Durmaz - 250541106

## Kullanılan Teknolojiler
- C#
- .NET (Windows Forms)
- `TcpListener` ve `TcpClient`
- `StreamReader` / `StreamWriter`
- `async` / `await`
- Harici NuGet paketi yok

## Proje Yapısı
- `ChatServer`: Sunucu uygulaması
- `ChatClient`: İstemci uygulaması

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/Efekaandurmaz/YMH219-ChatApp.git`
2. `YMH219-ChatApp.slnx` dosyasını Visual Studio ile açın.
3. `ChatServer` projesine sağ tıklayıp **Hata Ayıkla → Yeni Örnek Başlat** deyin, sunucuda **Başlat**'a basın (varsayılan port: 5000).
4. `ChatClient` projesi için aynısını yapın. İstediğiniz kadar istemci açabilirsiniz.
5. İstemcide bir kullanıcı adı yazıp **Bağlan**'a basın. Aynı bilgisayarda sunucu adresi `127.0.0.1` kalır, farklı bilgisayarlarda sunucunun IP adresi yazılır.

Not: Windows Güvenlik Duvarı izin isterse **Erişime izin ver** seçilmelidir.

## Temel Özellikler
- İstemci kullanıcı adı ile bağlanır
- Gönderilen ve alınan mesajlar saat bilgisiyle gösterilir
- Mesajlar bağlı tüm istemcilere dağıtılır (grup sohbeti)
- Bağlan, Mesaj Gönder ve Bağlantıyı Kes işlevleri
- Sunucuda bağlı istemciler (ad, adres, bağlanma saati) listelenir
- Bağlantı hataları uygulama kapanmadan kullanıcıya bildirilir
- Sunucu günlüğünde bağlanma, ayrılma ve mesaj kayıtları tutulur

## Ekran Görüntüleri
Sunucu ve istemci:

![Genel görünüm](screenshots/chat-genel.png)

Sunucu kapalıyken bağlantı hatası:

![Bağlantı hatası](screenshots/baglanti-hatasi.png)

## Bilinen Sınırlamalar
- Mesajlar şifrelenmez.
- Özel mesaj ve mesaj geçmişini dosyaya kaydetme özellikleri yoktur.
- Kullanıcı adlarının benzersiz olması kontrol edilmez.
