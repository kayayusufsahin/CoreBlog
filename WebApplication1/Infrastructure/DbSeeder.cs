using bussineslayer.Abstract;
using dataacseslayer.concreat;
using entity.conti;

namespace WebApplication1.Infrastructure
{
    /// <summary>
    /// İlk çalıştırmada admin hesabı, örnek kategoriler ve örnek blog yazıları oluşturur.
    /// Admin bilgileri appsettings(.Development).json -> "SeedAdmin" bölümünden okunur.
    /// </summary>
    public static class DbSeeder
    {
        public static void Seed(context db, IwriterServis writers, IConfiguration config, IWebHostEnvironment env)
        {
            // 1) Admin hesabı
            if (!db.writers.Any(w => w.writerrole == Roles.Admin))
            {
                var mail = config["SeedAdmin:Mail"];
                var password = config["SeedAdmin:Password"];
                if (!string.IsNullOrWhiteSpace(mail) && !string.IsNullOrWhiteSpace(password))
                {
                    var existing = db.writers.FirstOrDefault(w => w.writermail == mail);
                    if (existing != null)
                    {
                        existing.writerrole = Roles.Admin;
                        db.SaveChanges();
                    }
                    else
                    {
                        var admin = new writer
                        {
                            yazarName = config["SeedAdmin:Name"] ?? "Site Yöneticisi",
                            writermail = mail,
                            writerabout = "Sitenin yöneticisi.",
                            writeriamge = "/writer/assets/images/faces/face8.jpg",
                            writerstatuc = "true",
                            writerrole = Roles.Admin
                        };
                        writers.SetPassword(admin, password);
                        db.writers.Add(admin);
                        db.SaveChanges();
                    }
                }
            }

            // 2) Geliştirme ortamında sohbeti denemek için örnek yazarlar
            if (env.IsDevelopment() && config.GetValue<bool>("SeedDemoWriters") && !db.writers.Any(w => w.writerrole == Roles.Writer))
            {
                var demo = new[]
                {
                    ("Ayşe Yılmaz", "ayse@blog.com", "/writer/assets/images/faces/face2.jpg"),
                    ("Mehmet Demir", "mehmet@blog.com", "/writer/assets/images/faces/face3.jpg")
                };
                foreach (var (name, mail, img) in demo)
                {
                    if (db.writers.Any(w => w.writermail == mail)) continue;
                    var w = new writer
                    {
                        yazarName = name,
                        writermail = mail,
                        writerabout = "Örnek yazar hesabı.",
                        writeriamge = img,
                        writerstatuc = "true",
                        writerrole = Roles.Writer
                    };
                    writers.SetPassword(w, "Yazar123");
                    db.writers.Add(w);
                }
                db.SaveChanges();
            }

            // 3) Kategoriler
            if (!db.katagoris.Any())
            {
                db.katagoris.AddRange(
                    new katagori { katagoriName = "Yazılım", katagoriDescription = "Yazılım geliştirme yazıları", katagoristatus = true },
                    new katagori { katagoriName = "Teknoloji", katagoriDescription = "Teknoloji dünyasından haberler", katagoristatus = true },
                    new katagori { katagoriName = "Yapay Zeka", katagoriDescription = "Yapay zeka ve derin öğrenme", katagoristatus = true },
                    new katagori { katagoriName = "Veritabanı", katagoriDescription = "SQL ve veritabanı yönetimi", katagoristatus = true });
                db.SaveChanges();
            }

            // 4) Örnek blog yazıları
            if (!db.blogs.Any())
            {
                var author = db.writers.OrderBy(w => w.yazarID).FirstOrDefault();
                var cats = db.katagoris.OrderBy(k => k.katagoriID).ToList();
                if (author != null && cats.Count > 0)
                {
                    db.blogs.AddRange(
                        new blog
                        {
                            title = "ASP.NET Core 9 ile Blog Geliştirme",
                            blogcontent = "Bu yazıda katmanlı mimari ile ASP.NET Core 9 üzerinde bir blog uygulamasının nasıl geliştirildiğini anlatıyoruz. Entity, DataAccess ve Business katmanları ile temiz bir yapı kurulur.",
                            blogbüyükresim = "/web/images/b1.jpg",
                            blogküçükresim = "/web/images/1.jpg",
                            creatdate = DateTime.Now.AddDays(-2),
                            katagoriID = cats[0].katagoriID,
                            yazarID = author.yazarID
                        },
                        new blog
                        {
                            title = "SignalR ile Gerçek Zamanlı Sohbet",
                            blogcontent = "SignalR, sunucu ile tarayıcı arasında gerçek zamanlı iletişim kurmayı çok kolaylaştırır. Bu projede kullanıcıların birbirleriyle anlık mesajlaşabilmesi için SignalR kullanıldı.",
                            blogbüyükresim = "/web/images/b2.jpg",
                            blogküçükresim = "/web/images/2.jpg",
                            creatdate = DateTime.Now.AddDays(-1),
                            katagoriID = cats[Math.Min(1, cats.Count - 1)].katagoriID,
                            yazarID = author.yazarID
                        },
                        new blog
                        {
                            title = "Yapay Zekaya Giriş",
                            blogcontent = "Yapay zeka; makine öğrenmesi, derin öğrenme ve doğal dil işleme gibi alt alanlardan oluşur. Bu yazıda temel kavramları sade bir dille ele alıyoruz.",
                            blogbüyükresim = "/web/images/b3.jpg",
                            blogküçükresim = "/web/images/3.jpg",
                            creatdate = DateTime.Now,
                            katagoriID = cats[Math.Min(2, cats.Count - 1)].katagoriID,
                            yazarID = author.yazarID
                        });
                    db.SaveChanges();
                }
            }

            // 5) Hakkımızda
            if (!db.abouts.Any())
            {
                db.abouts.Add(new about
                {
                    aboutdetails1 = "Merhaba! Ben Yusuf Şahin Kaya. Bilgisayar programcılığı alanında eğitim aldım ve kendimi sürekli geliştirmeye ve yeni teknolojiler öğrenmeye önem veriyorum.",
                    aboutdetails2 = "Bu blog sayfasında yazılım, web programlama, veritabanı ve yapay zeka konularındaki bilgi ve deneyimlerimi paylaşıyorum."
                });
                db.SaveChanges();
            }
        }
    }
}
