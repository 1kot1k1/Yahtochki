using AzureYachts.Models;
using System.Linq;

namespace AzureYachts.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Проверяем, есть ли база вообще
            context.Database.EnsureCreated();

            // Если в таблице Yachts уже что-то есть, то ничего не делаем
            if (context.Yachts.Any())
            {
                return;
            }

            // Иначе — создаем массив наших яхт
            var yachts = new Yacht[]
            {
                // ГИДРОЦИКЛЫ
                new Yacht { Name = "Yamaha FX Cruiser SVHO", Price = "$ 22,000", ImageUrl = "https://motosurfing.com/upload/iblock/fc1/vxf828me3tu07104hkaj052hzkiqs767.jpg", Description = "Этот трехместный круизер сочетает устойчивость и маневренность.", Length = "⚡ 250л.с.", Cabins = "👥 3 чел.", Speed = "🚀 59 уз." },
                new Yacht { Name = "Sea-Doo GTX Limited 300", Price = "$ 40,222", ImageUrl = "https://avatars.mds.yandex.net/i?id=a8e80217fc3e20bcd114f64ef1da17d4_l-5291510-images-thumbs&n=13", Description = "Топовая модель люксовой линейки. Двигатель Rotax 1630 ACE.", Length = "⚡ 300л.с.", Cabins = "👥 3 чел.", Speed = "🚀 60 уз." },
                new Yacht { Name = "Kawasaki Jet Ski Ultra", Price = "$ 41,600", ImageUrl = "https://avatars.mds.yandex.net/i?id=e74e2b20ff08c896a31b549fc7afad23_l-12855278-images-thumbs&n=13", Description = "Флагман линейки. Мощь и комфорт в одном корпусе.", Length = "⚡ 300л.с.", Cabins = "👥 3 чел.", Speed = "🚀 58 уз." },
                
                // КАТЕРА
                new Yacht { Name = "Greenline 45 Fly", Price = "€ 379,500", ImageUrl = "https://i.pinimg.com/1200x/08/94/90/0894903ecac60e7a0eaa75e681e2d67e.jpg", Description = "Экологичная гибридная яхта с огромным флайбриджем.", Length = "⚓ 14,4м", Cabins = "🛏️ 3 Каюты", Speed = "🚀 29 уз." },
                new Yacht { Name = "Sealine 335", Price = "€ 379,789", ImageUrl = "https://avatars.mds.yandex.net/i?id=1d991e4635f94354682b333f9858102c_l-4580923-images-thumbs&n=13", Description = "Отличная добротная модель. Немецкая сборка.", Length = "⚓ 10,3м", Cabins = "🛏️ 2 Каюты", Speed = "🚀 31 уз." },
                new Yacht { Name = "Fjord 40 Open", Price = "€ 450,000", ImageUrl = "https://avatars.mds.yandex.net/i?id=575f320d5fd75543f83ad130a06458ed_l-4900921-images-thumbs&ref=rim&n=13&w=1980&h=1485", Description = "На борту 12 мест, очень шустрая лодка.", Length = "⚓ 12м", Cabins = "🛏️ 1 Каюта", Speed = "🚀 40 уз." },
                new Yacht { Name = "Beneteau GT 36", Price = "$ 469,780", ImageUrl = "https://www.beneteau.com/sites/default/files/styles/standard_large/public/2023-02/gran-turismo-36-ext7.jpg.webp?itok=xy8UW5FC", Description = "Прекрасный вариант для веселой прогулки. Панорамная крыша.", Length = "⚓ 11,5м", Cabins = "🛏️ 2 Каюты", Speed = "🚀 35 уз." },

                // МЕГА-ЯХТЫ
                new Yacht { Name = "Sunreef Power", Price = "€ 67M", ImageUrl = "https://sunreef-superyachts.com/wp-content/uploads/sites/2/2023/05/power-49m.jpeg", Description = "49-метровый многокорпусный суперкатамаран. Радикальный дизайн.", Length = "⚓ 49м", Cabins = "🛏️ 22 Кают", Speed = "🚀 18 уз." },
                new Yacht { Name = "Lurssen Kismet", Price = "€ 169M", ImageUrl = "https://avatars.mds.yandex.net/i?id=c21bae4e29ad7a376f70a252ed0fa81a_l-5345494-images-thumbs&n=13", Description = "Королевская роскошь. Спа-салон и кинотеатр.", Length = "⚓ 122м", Cabins = "🛏️ 8 Кают", Speed = "🚀 18 уз." },
                new Yacht { Name = "Elefsis Maryah", Price = "€ 270M", ImageUrl = "https://yachtharbour.com/static/images/y/large_842_12d0b.jpg", Description = "Дизайн от H2 Yacht Design. Бывшее исследовательское судно.", Length = "⚓ 125м", Cabins = "🛏️ 27 Кают", Speed = "🚀 18 уз." },
                new Yacht { Name = "Lurssen Crescent", Price = "$ 600M", ImageUrl = "https://i.pinimg.com/736x/61/87/bf/6187bf59768c579f24824154ce743dad.jpg", Description = "Уникальный черный корпус, стеклянный атриум и вертолетная площадка.", Length = "⚓ 135м", Cabins = "🛏️ 9 Кают", Speed = "🚀 15 уз." },
                new Yacht { Name = "Lurssen Dragonfly", Price = "€ 600M", ImageUrl = "https://imageio.forbes.com/specials-images/imageserve/675c816e12724c3f304c4f03/0x0.jpg?format=jpg&crop=2458,1219,x366,y246,safe&height=600&width=1200&fit=bounds", Description = "Серебристый корпус. Одна из самых эффективных и быстрых суперяхт.", Length = "⚓ 137м", Cabins = "🛏️ 53 Каюты", Speed = "🚀 24 уз." }
            };

            // Добавляем их в базу и сохраняем
            foreach (var y in yachts)
            {
                context.Yachts.Add(y);
            }
            context.SaveChanges();
        }
    }
}