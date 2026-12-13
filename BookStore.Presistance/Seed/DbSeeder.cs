using BookStore.Application.IServices;
using BookStore.Domain.Entities;
using BookStore.Domain.Enums;
using BookStore.Presistance.Context;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Presistance.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(BookStoreDbContext context, IPasswordHasher passwordHasher)
        {
            await context.Database.MigrateAsync();

            var now = DateTime.UtcNow;

            // 1. Users
            if (!await context.Users.IgnoreQueryFilters().AnyAsync())
            {
                var users = new List<User>
                {
                    new()
                    {
                        FullName = "Store Admin",
                        Email = "admin@bookstore.com",
                        PasswordHash = passwordHasher.Hash("Admin@123"),
                        PhoneNumber = "+20-100-000-0100",
                        Role = UserRole.Admin,
                        CreatedAt = now.AddDays(-30)
                    }
                };

                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
            }

            // 2. Categories (Mushafs & Quran Parts — Bilingual EN / AR)
            if (!await context.Categories.IgnoreQueryFilters().AnyAsync())
            {
                var categories = new List<Category>
                {
                    new()
                    {
                        Name = "Complete Mushafs",
                        NameAr = "المصاحف الكاملة",
                        Description = "Authentic full copies of the Holy Quran in Uthmani script (Hafs & Warsh).",
                        DescriptionAr = "مصاحف كاملة معتمدة بالرسم العثماني بروايتي حفص وورش.",
                        CreatedAt = now.AddDays(-30)
                    },
                    new()
                    {
                        Name = "Quran Parts (Juz Sets)",
                        NameAr = "أجزاء القرآن الكريم",
                        Description = "Individual Juz booklets and complete 30-part sets ideal for memorization and group recitation.",
                        DescriptionAr = "أجزاء منفردة ومجموعات الثلاثين جزءاً المثالية للحفظ والمراجعة والختمات الجماعية.",
                        CreatedAt = now.AddDays(-30)
                    },
                    new()
                    {
                        Name = "Tajweed Mushafs",
                        NameAr = "مصاحف التجويد الملوّنة",
                        Description = "Color-coded Tajweed rules to assist accurate and melodious Quran recitation.",
                        DescriptionAr = "مصاحف مرمّزة بالألوان لأحكام التجويد لتيسير التلاوة الصحيحة.",
                        CreatedAt = now.AddDays(-30)
                    },
                    new()
                    {
                        Name = "Tafsir & Translation",
                        NameAr = "مصاحف التفسير والترجمة",
                        Description = "Mushafs accompanied by concise Arabic Tafsir or side-by-side English meanings.",
                        DescriptionAr = "مصاحف مزوّدة بالتفسير الميسّر أو ترجمة معاني القرآن الكريم للغة الإنجليزية.",
                        CreatedAt = now.AddDays(-30)
                    },
                    new()
                    {
                        Name = "Gift & Velvet Mushafs",
                        NameAr = "مصاحف الهدايا والقطيفة",
                        Description = "Luxury velvet-bound Mushafs and gold-embossed keepsake boxes for Ramadan, Eid, and weddings.",
                        DescriptionAr = "مصاحف فاخرة بغلاف قطيفة وصناديق مذهّبة مناسبة لهدايا رمضان والأعياد والمناسبات.",
                        CreatedAt = now.AddDays(-30)
                    },
                    new()
                    {
                        Name = "Pocket & Large Print",
                        NameAr = "مصاحف الجيب والخط الكبير",
                        Description = "Compact zippered travel Mushafs and extra-large print editions for comfortable reading and Qiyam.",
                        DescriptionAr = "مصاحف الجيب بسحّاب للسفر ومصاحف الجوامعي والخط الكبير للقراءة المريحة والقيام.",
                        CreatedAt = now.AddDays(-30)
                    }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            // 3. Books (Mushafs & Quran Parts)
            if (!await context.Books.IgnoreQueryFilters().AnyAsync())
            {
                var catMap = await context.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);

                var books = new List<Book>
                {
                    new()
                    {
                        Title = "Madinah Mushaf (Standard 15-Line Uthmani)",
                        TitleAr = "مصحف المدينة المنورة (الرسم العثماني - ١٥ سطراً)",
                        Author = "King Fahd Complex · Hafs an Asim",
                        AuthorAr = "مجمع الملك فهد · برواية حفص عن عاصم",
                        Isbn = "9789960770017",
                        Description = "The classic 15-line Madinah Mushaf printed on warm cream chamois paper with crisp Uthmani calligraphy by Sheikh Uthman Taha and durable embossed hardcover.",
                        DescriptionAr = "مصحف المدينة المنورة الكلاسيكي ١٥ سطراً، مطبوع على ورق شامواه كريمي مريح للعين بخط الخطاط الشيخ عثمان طه مع غلاف فاخر مقوّى.",
                        Price = 250.00m,
                        DiscountPrice = 195.00m,
                        StockQuantity = 40,
                        CoverImageUrl = "/uploads/books/mushaf-madinah.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2024, 3, 1),
                        PageCount = 604,
                        Language = "Arabic",
                        IsFeatured = true,
                        CategoryId = catMap["Complete Mushafs"],
                        CreatedAt = now.AddDays(-20)
                    },
                    new()
                    {
                        Title = "Complete 30-Juz Quran Parts Box Set",
                        TitleAr = "مجموعة أجزاء القرآن الكريم الكاملة (٣٠ جزءاً في صندوق فاخر)",
                        Author = "Uthmani Script · 30 Separate Booklets",
                        AuthorAr = "الرسم العثماني · ٣٠ جزءاً منفصلاً",
                        Isbn = "9789960770024",
                        Description = "A complete boxed collection of 30 individual Quran Juz booklets in matching gold-stamped covers. Ideal for family Khatmah, mosques, and memorization circles.",
                        DescriptionAr = "مجموعة متكاملة تضم ٣٠ جزءاً منفصلاً من القرآن الكريم داخل صندوق فاخر مذهّب، مثالية لختمات العائلة وحلقات التحفيظ والمساجد.",
                        Price = 650.00m,
                        DiscountPrice = 550.00m,
                        StockQuantity = 22,
                        CoverImageUrl = "/uploads/books/juz-30-set.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2025, 1, 15),
                        PageCount = 620,
                        Language = "Arabic",
                        IsFeatured = true,
                        CategoryId = catMap["Quran Parts (Juz Sets)"],
                        CreatedAt = now.AddDays(-18)
                    },
                    new()
                    {
                        Title = "Color-Coded Tajweed Mushaf (Medium Hardcover)",
                        TitleAr = "مصحف التجويد الملوّن (حجم وسط - غلاف فاخر)",
                        Author = "Dar Al-Maarifah · Hafs an Asim",
                        AuthorAr = "دار المعرفة · برواية حفص عن عاصم",
                        Isbn = "9789933423101",
                        Description = "Color-coded Tajweed Mushaf with an easy color key at the bottom of every page for Ghunnah, Qalqalah, Madd, and Idgham rules.",
                        DescriptionAr = "مصحف التجويد الملوّن مع دليل ألوان مبسّط أسفل كل صفحة لأحكام الغنة والقلقلة والمدود والإدغام لتيسير التلاوة المتقنة.",
                        Price = 320.00m,
                        DiscountPrice = 275.00m,
                        StockQuantity = 30,
                        CoverImageUrl = "/uploads/books/mushaf-tajweed.svg",
                        Publisher = "Dar Al-Maarifah",
                        PublishedDate = new DateTime(2024, 6, 10),
                        PageCount = 604,
                        Language = "Arabic",
                        IsFeatured = true,
                        CategoryId = catMap["Tajweed Mushafs"],
                        CreatedAt = now.AddDays(-16)
                    },
                    new()
                    {
                        Title = "Juz Amma (Part 30) — Memorization & Tajweed Booklet",
                        TitleAr = "جزء عمّ (الجزء الثلاثون) — طبعة الحفظ والتجويد",
                        Author = "Hafs an Asim · Large Clear Font",
                        AuthorAr = "برواية حفص عن عاصم · خط كبير وواضح",
                        Isbn = "9789960770031",
                        Description = "Dedicated Part 30 (Juz Amma) booklet featuring large clear Uthmani lettering, color-coded Tajweed highlights, and durable matte cover for students and children.",
                        DescriptionAr = "جزء عمّ منفرد بخط عثماني كبير وواضح مع تلوين أحكام التجويد وغلاف متين، مناسب للطلاب والأطفال وحلقات التحفيظ.",
                        Price = 45.00m,
                        StockQuantity = 65,
                        CoverImageUrl = "/uploads/books/juz-amma.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2025, 2, 1),
                        PageCount = 32,
                        Language = "Arabic",
                        IsFeatured = true,
                        CategoryId = catMap["Quran Parts (Juz Sets)"],
                        CreatedAt = now.AddDays(-15)
                    },
                    new()
                    {
                        Title = "Juz Tabarak (Part 29) — Tajweed Edition",
                        TitleAr = "جزء تبارك (الجزء التاسع والعشرون) — طبعة التجويد",
                        Author = "Hafs an Asim · Color-Coded Tajweed",
                        AuthorAr = "برواية حفص عن عاصم · تجويد ملوّن",
                        Isbn = "9789960770048",
                        Description = "Standalone Part 29 (Surah Al-Mulk through Al-Mursalat) printed on anti-glare cream paper with Tajweed color guidance and Surah index.",
                        DescriptionAr = "الجزء التاسع والعشرون منفرداً (من سورة الملك إلى المرسلات) مطبوع على ورق كريمي مريح مع ألوان التجويد وفهرس السور.",
                        Price = 45.00m,
                        StockQuantity = 48,
                        CoverImageUrl = "/uploads/books/juz-tabarak.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2025, 2, 1),
                        PageCount = 32,
                        Language = "Arabic",
                        IsFeatured = false,
                        CategoryId = catMap["Quran Parts (Juz Sets)"],
                        CreatedAt = now.AddDays(-14)
                    },
                    new()
                    {
                        Title = "Juz Qad Samia (Part 28) — Hifz & Review Booklet",
                        TitleAr = "جزء قد سمع (الجزء الثامن والعشرون) — للحفظ والمراجعة",
                        Author = "Hafs an Asim · Uthmani Script",
                        AuthorAr = "برواية حفص عن عاصم · الرسم العثماني",
                        Isbn = "9789960770055",
                        Description = "Standalone Part 28 booklet designed for Hifz students, with generous margins for teacher notes and clear verse numbering.",
                        DescriptionAr = "الجزء الثامن والعشرون منفرداً لطلاب الحفظ والمراجعة، بهوامش مريحة لملاحظات المعلم وترقيم واضح للآيات.",
                        Price = 45.00m,
                        StockQuantity = 38,
                        CoverImageUrl = "/uploads/books/juz-qad-samia.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2025, 2, 1),
                        PageCount = 32,
                        Language = "Arabic",
                        IsFeatured = false,
                        CategoryId = catMap["Quran Parts (Juz Sets)"],
                        CreatedAt = now.AddDays(-13)
                    },
                    new()
                    {
                        Title = "Mushaf with Al-Tafsir Al-Muyassar (Margin Commentary)",
                        TitleAr = "مصحف التفسير الميسّر (تفسير بالهامش)",
                        Author = "Prepared by Scholars of Tafsir",
                        AuthorAr = "إعداد نخبة من علماء التفسير",
                        Isbn = "9789960770062",
                        Description = "Complete Uthmani Mushaf paired with concise, easy-to-understand Al-Tafsir Al-Muyassar commentary along the outer margins of every page.",
                        DescriptionAr = "مصحف كامل بالرسم العثماني مزوّد بالتفسير الميسّر الواضح على هوامش كل صفحة لتدبّر معاني الآيات أثناء التلاوة.",
                        Price = 380.00m,
                        DiscountPrice = 320.00m,
                        StockQuantity = 18,
                        CoverImageUrl = "/uploads/books/mushaf-tafsir.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2024, 9, 1),
                        PageCount = 612,
                        Language = "Arabic",
                        IsFeatured = true,
                        CategoryId = catMap["Tafsir & Translation"],
                        CreatedAt = now.AddDays(-11)
                    },
                    new()
                    {
                        Title = "The Noble Quran — Arabic & English Side-by-Side",
                        TitleAr = "القرآن الكريم مع ترجمة المعاني باللغة الإنجليزية",
                        Author = "Saheeh International Translation",
                        AuthorAr = "ترجمة صحيح إنترناشونال · عربي / إنجليزي",
                        Isbn = "9789960770079",
                        Description = "Bilingual Mushaf presenting the Arabic Uthmani text alongside the clear modern English translation by Saheeh International, with helpful footnotes.",
                        DescriptionAr = "مصحف ثنائي اللغة يعرض النص القرآني بالرسم العثماني مقابلاً لترجمة المعاني الإنجليزية المعتمدة مع حواشٍ توضيحية.",
                        Price = 420.00m,
                        StockQuantity = 25,
                        CoverImageUrl = "/uploads/books/mushaf-english.svg",
                        Publisher = "Al-Muntada Press",
                        PublishedDate = new DateTime(2024, 11, 1),
                        PageCount = 920,
                        Language = "Arabic / English",
                        IsFeatured = true,
                        CategoryId = catMap["Tafsir & Translation"],
                        CreatedAt = now.AddDays(-10)
                    },
                    new()
                    {
                        Title = "Royal Velvet Gift Mushaf with Gold Keepsake Box",
                        TitleAr = "مصحف الهدايا الفاخر (غلاف قطيفة مع صندوق مذهّب)",
                        Author = "Luxury Gift Edition · Hafs an Asim",
                        AuthorAr = "طبعة الهدايا الفاخرة · برواية حفص عن عاصم",
                        Isbn = "9789960770086",
                        Description = "Hand-finished burgundy velvet hardcover Mushaf with intricate gold-foil arabesque medallion, ribbon bookmark, and matching presentation box.",
                        DescriptionAr = "مصحف فاخر بغلاف قطيفة عنابي وزخرفة إسلامية مذهّبة مع فاصل قماشي وصندوق هدايا متناسق مثالي للمناسبات.",
                        Price = 550.00m,
                        DiscountPrice = 480.00m,
                        StockQuantity = 4,
                        CoverImageUrl = "/uploads/books/mushaf-velvet-gift.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2025, 3, 1),
                        PageCount = 604,
                        Language = "Arabic",
                        IsFeatured = true,
                        CategoryId = catMap["Gift & Velvet Mushafs"],
                        CreatedAt = now.AddDays(-8)
                    },
                    new()
                    {
                        Title = "Tahajjud & Qiyam Extra-Large Mushaf (Jawami Size)",
                        TitleAr = "مصحف القيام والخط الكبير (حجم الجوامعي)",
                        Author = "Extra-Large Clear Script · 24 × 34 cm",
                        AuthorAr = "خط كبير جداً مريح للقراءة · ٢٤ × ٣٤ سم",
                        Isbn = "9789960770093",
                        Description = "Oversized Jawami edition specifically crafted for Qiyam al-Layl stands and seniors seeking effortless, strain-free reading.",
                        DescriptionAr = "مصحف حجم الجوامعي الكبير المصمّم خصيصاً لحوامل القيام وكبار السن لقراءة واضحة ومريحة دون إجهاد للعين.",
                        Price = 490.00m,
                        StockQuantity = 3,
                        CoverImageUrl = "/uploads/books/mushaf-tahajjud.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2024, 12, 1),
                        PageCount = 604,
                        Language = "Arabic",
                        IsFeatured = false,
                        CategoryId = catMap["Pocket & Large Print"],
                        CreatedAt = now.AddDays(-6)
                    },
                    new()
                    {
                        Title = "Pocket Zippered Leather Mushaf (Travel Size)",
                        TitleAr = "مصحف الجيب بغلاف جلدي وسحّاب للسفر",
                        Author = "Compact 8 × 12 cm · Hafs an Asim",
                        AuthorAr = "حجم جيب عملي ٨ × ١٢ سم · حفص عن عاصم",
                        Isbn = "9789960770109",
                        Description = "Protective zippered leatherette cover with gilded page edges. Fits effortlessly into a pocket or handbag for daily wird on the go.",
                        DescriptionAr = "مصحف جيب عملي بغلاف جلدي بسحّاب يحمي الصفحات وحواف مذهّبة، مثالي للورد اليومي أثناء السفر والتنقل.",
                        Price = 140.00m,
                        StockQuantity = 34,
                        CoverImageUrl = "/uploads/books/mushaf-pocket.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2025, 1, 5),
                        PageCount = 604,
                        Language = "Arabic",
                        IsFeatured = false,
                        CategoryId = catMap["Pocket & Large Print"],
                        CreatedAt = now.AddDays(-4)
                    },
                    new()
                    {
                        Title = "Mushaf Warsh an Nafi (Maghribi Calligraphic Edition)",
                        TitleAr = "المصحف الشريف برواية ورش عن نافع",
                        Author = "Warsh an Nafi · Azraq Recitation",
                        AuthorAr = "برواية ورش عن نافع من طريق الأزرق",
                        Isbn = "9789960770116",
                        Description = "Authentic Warsh an Nafi edition printed with clear vocalization marks, Hizb & Thumn ornaments, and stitched lay-flat binding.",
                        DescriptionAr = "طبعة متقنة برواية ورش عن نافع مع ضبط واضح للحركات وعلامات الأحزاب والأثمان وتجليد خيطي متين.",
                        Price = 290.00m,
                        StockQuantity = 5,
                        CoverImageUrl = "/uploads/books/mushaf-warsh.svg",
                        Publisher = "Dar Al-Noor Press",
                        PublishedDate = new DateTime(2024, 10, 10),
                        PageCount = 604,
                        Language = "Arabic",
                        IsFeatured = false,
                        CategoryId = catMap["Complete Mushafs"],
                        CreatedAt = now.AddDays(-2)
                    }
                };

                await context.Books.AddRangeAsync(books);
                await context.SaveChangesAsync();
            }
        }
    }
}
