Hafta 2

1) Cihaz sınıfı ikinci haftada soyut (abstract) bir sınıfa dönüştürüldü. Cihaz türlerini artık alt sınıflar temsil ettiği için CihazTuru enum'ı ve Tur özelliği kaldırıldı. Ortak özellikler (Kimlik, Ad, AcikMi) ile Ac ve Kapat bu sınıfta tutuldu. BilgileriGoster metodu ise her alt sınıf kendi bilgilerini yazdırabilsin diye abstract yapıldı.

2) Başlangıçta tüm cihazlar yalnızca açılıp kapatıldığı için tek sınıf yeterliydi. İkinci haftada lambaya parlaklık, klimaya ise hedef sıcaklık ayarı gibi özellikler eklenince cihazların davranışları birbirinden ayrıştı. Artık her cihazın farklı özellikleri ve kuralları olduğu için birbirlerinden ayrıldılar. Bunları tek sınıfta toplamak kodu karmaşıklaştıracağı için her biri Cihaz sınıfından türetilen ayrı bir sınıf olarak yazıldı.

3) IAyarlanabilir arayüzü, bir cihazın açılıp kapanma dışında ek bir ayara sahip olduğunu belirtir. Sadece lamba ve klima ayarlanabildiği için bu arayüz yalnızca onlara uygulandı. Güvenlik sistemi sadece açılıp kapatıldığı için gereksiz yere ayarlama metodu içermesi engellendi.

Hafta 3

1) İkinci haftada Program sınıfı hem menüyü hem de cihaz işlemlerini yönetiyordu. Bu sorumlulukları ayırmak için CihazYoneticisi oluşturuldu. Cihaz listesi ile ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemleri bu sınıftadır. Program ise kullanıcı menüsüyle ilgilenir.

2) CihazYoneticisi'nin direkt olarak KonsolBildirimServisi'ne bağlı olması durumunda ileride SMS veya farklı bir bildirim yöntemine geçilmek istendiğinde CihazYoneticisi sınıfında değişiklikler yapmak gerekecekti. Bu yüzden IBildirimServisi arayüzüne bağlıdır. Bu sayede yeni bir bildirim yöntemi eklendiğinde sadece arayüzü uygulayan yeni bir sınıf yazılması yeterli olacaktır.

3) CihazYoneticisi bildirim servisini kendisi oluştursaydı belirli bir sınıfa bağımlı olurdu. Bu yüzden servis constructor üzerinden verilmektedir. Bu sayede kullanılacak olan servis dışarıdan seçilebilir, sınıf ile servis arasında gevşek bağlılık kurulabilir, farklı bir bildirim servisine geçiş kolayca yapılabilir ve sınıf bağımsız olarak kolayca test edilebilir. Bu yönteme Dependency Injection denir.

4) SOLID Prensipleri ve Kullanım Amaçları:

Single Responsibility Principle (Tek Sorumluluk Prensibi): Her sınıfın tek bir görevi üstlenmesini sağlayarak birindeki değişikliğin diğerlerini etkilemesini azaltmak amaçlanır. Menü ve kullanıcı girdisi Program'da, cihaz yönetimi ve işlemleri CihazYoneticisi'nde, bildirim gönderme ise KonsolBildirimServisi'ndedir.

Open/Closed Principle (Açık/Kapalı Prensibi): Kodu değişikliğe kapalı, gelişime açık tutmak amaçlanır. Çalışan kodu değiştirmeden yeni davranış eklenir. Yeni bir bildirim servisi CihazYoneticisi kodu değiştirilmeden eklenebilir.

Liskov Substitution Principle (Liskov Yerine Geçme Prensibi): Bir temel sınıf veya arayüzün beklendiği her yerde, ondan türetilen alt sınıfların programın işleyişini bozmadan kullanılabilmesi amaçlanır. Lamba, Klima ve GuvenlikSistemi, Cihaz beklenen her yerde kullanılabilir. Herhangi bir IBildirimServisi uygulaması da birbirinin yerine sistemi bozmadan geçebilir.

Interface Segregation Principle (Arayüz Ayrımı Prensibi): Sınıfların ihtiyaç duymadığı metotları uygulamaya zorlanmaması amaçlanır. Ayarlama özelliği IAyarlanabilir, bildirim özelliği IBildirimServisi arayüzleriyle ayrıldığı için GuvenlikSistemi gereksiz ayarlama metotlarını üstlenmek zorunda kalmaz.

Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi): Üst seviye sınıfların alt seviye somut sınıflara bağımlı olmasını önlemek ve sınıflar arasındaki sıkı bağımlılığı azaltmak amaçlanır. CihazYoneticisi doğrudan somut KonsolBildirimServisi sınıfına değil, IBildirimServisi arayüzüne bağımlıdır. 
