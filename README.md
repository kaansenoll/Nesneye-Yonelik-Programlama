Hafta 2

1. Cihaz sınıfı ikinci haftada soyut (abstract) bir sınıfa dönüştürüldü. Cihaz türlerini artık alt sınıflar temsil ettiği için CihazTuru enum'ı ve Tur özelliği kaldırıldı. Ortak özellikler (Kimlik, Ad, AcikMi) ile Ac ve Kapat bu sınıfta tutuldu. BilgileriGoster metodu ise her alt sınıf kendi bilgilerini yazdırabilsin diye abstract yapıldı.

2. Başlangıçta tüm cihazlar yalnızca açılıp kapatıldığı için tek sınıf yeterliydi. İkinci haftada lambaya parlaklık, klimaya ise hedef sıcaklık ayarı gibi özellikler eklenince cihazların davranışları birbirinden ayrıştı. Artık her cihazın farklı özellikleri ve kuralları olduğu için birbirlerinden ayrıldılar. Bunları tek sınıfta toplamak kodu karmaşıklaştıracağı için her biri Cihaz sınıfından türetilen ayrı bir sınıf olarak yazıldı.

3. IAyarlanabilir arayüzü, bir cihazın açılıp kapanma dışında ek bir ayara sahip olduğunu belirtir. Sadece lamba ve klima ayarlanabildiği için bu arayüz yalnızca onlara uygulandı. Güvenlik sistemi sadece açılıp kapatıldığı için gereksiz yere ayarlama metodu içermesi engellendi.


