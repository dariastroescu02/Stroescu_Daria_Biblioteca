using Microsoft.EntityFrameworkCore;
using Biblioteca.Models;

namespace Biblioteca.Data;

public static class LibrarySeed
{
    public static void Seed(LibraryContext context)
    {
        if (context.Book.Any()) return;

        var genres = new Dictionary<string, Genre>();
        foreach (var name in new[] { "Clasic universal", "Fantasy", "Istorie si eseu", "Nuvela", "Poezie", "Politist", "Programare", "Roman romanesc", "SF" })
            genres[name] = new Genre { Name = name };
        context.Genre.AddRange(genres.Values);

        var authors = new Dictionary<string, Author>
        {
            ["Mihail Sadoveanu"] = new Author { FirstName = "Mihail", LastName = "Sadoveanu" },
            ["George Calinescu"] = new Author { FirstName = "George", LastName = "Calinescu" },
            ["Mircea Eliade"] = new Author { FirstName = "Mircea", LastName = "Eliade" },
            ["Liviu Rebreanu"] = new Author { FirstName = "Liviu", LastName = "Rebreanu" },
            ["Marin Preda"] = new Author { FirstName = "Marin", LastName = "Preda" },
            ["Camil Petrescu"] = new Author { FirstName = "Camil", LastName = "Petrescu" },
            ["Mateiu Caragiale"] = new Author { FirstName = "Mateiu", LastName = "Caragiale" },
            ["Ioan Slavici"] = new Author { FirstName = "Ioan", LastName = "Slavici" },
            ["Ion Creanga"] = new Author { FirstName = "Ion", LastName = "Creanga" },
            ["Mihai Eminescu"] = new Author { FirstName = "Mihai", LastName = "Eminescu" },
            ["George Bacovia"] = new Author { FirstName = "George", LastName = "Bacovia" },
            ["Tudor Arghezi"] = new Author { FirstName = "Tudor", LastName = "Arghezi" },
            ["Isaac Asimov"] = new Author { FirstName = "Isaac", LastName = "Asimov" },
            ["Frank Herbert"] = new Author { FirstName = "Frank", LastName = "Herbert" },
            ["Stanislaw Lem"] = new Author { FirstName = "Stanislaw", LastName = "Lem" },
            ["William Gibson"] = new Author { FirstName = "William", LastName = "Gibson" },
            ["Ursula K. Le Guin"] = new Author { FirstName = "Ursula K.", LastName = "Le Guin" },
            ["J.R.R. Tolkien"] = new Author { FirstName = "J.R.R.", LastName = "Tolkien" },
            ["Patrick Rothfuss"] = new Author { FirstName = "Patrick", LastName = "Rothfuss" },
            ["Terry Pratchett"] = new Author { FirstName = "Terry", LastName = "Pratchett" },
            ["Agatha Christie"] = new Author { FirstName = "Agatha", LastName = "Christie" },
            ["Arthur Conan Doyle"] = new Author { FirstName = "Arthur Conan", LastName = "Doyle" },
            ["Umberto Eco"] = new Author { FirstName = "Umberto", LastName = "Eco" },
            ["Stieg Larsson"] = new Author { FirstName = "Stieg", LastName = "Larsson" },
            ["Robert C. Martin"] = new Author { FirstName = "Robert C.", LastName = "Martin" },
            ["David Thomas"] = new Author { FirstName = "David", LastName = "Thomas" },
            ["Martin Kleppmann"] = new Author { FirstName = "Martin", LastName = "Kleppmann" },
            ["Jon Skeet"] = new Author { FirstName = "Jon", LastName = "Skeet" },
            ["Eric Evans"] = new Author { FirstName = "Eric", LastName = "Evans" },
            ["Yuval Noah Harari"] = new Author { FirstName = "Yuval Noah", LastName = "Harari" },
            ["Jared Diamond"] = new Author { FirstName = "Jared", LastName = "Diamond" },
            ["Lucian Boia"] = new Author { FirstName = "Lucian", LastName = "Boia" },
            ["Nicolae Steinhardt"] = new Author { FirstName = "Nicolae", LastName = "Steinhardt" },
            ["Ana Exemplu"] = new Author { FirstName = "Ana", LastName = "Exemplu" },
            ["George Orwell"] = new Author { FirstName = "George", LastName = "Orwell" },
            ["Jane Austen"] = new Author { FirstName = "Jane", LastName = "Austen" },
            ["Feodor Dostoievski"] = new Author { FirstName = "Feodor", LastName = "Dostoievski" },
        };
        context.Author.AddRange(authors.Values);
        context.SaveChanges();

        var books = new List<Book>
        {
            new() { Title = "Baltagul", Year = 1930, Price = 32m, Author = authors["Mihail Sadoveanu"], Genre = genres["Roman romanesc"],
                    Description = "O femeie din munti porneste pe urmele sotului disparut si reconstituie, cu rabdare si intuitie, drumul acestuia." },
            new() { Title = "Enigma Otiliei", Year = 1938, Price = 45m, Author = authors["George Calinescu"], Genre = genres["Roman romanesc"],
                    Description = "Un tanar orfan ajunge in casa unei familii bucurestene in care mostenirea si iubirea se amesteca." },
            new() { Title = "Maitreyi", Year = 1933, Price = 38m, Author = authors["Mircea Eliade"], Genre = genres["Roman romanesc"],
                    Description = "Un inginer european in India traieste o iubire care ii pune la incercare convingerile si cultura." },
            new() { Title = "Ion", Year = 1920, Price = 42m, Author = authors["Liviu Rebreanu"], Genre = genres["Roman romanesc"],
                    Description = "Un taran ardelean este sfasiat intre dorinta de pamant si chemarea iubirii." },
            new() { Title = "Morometii", Year = 1955, Price = 48m, Author = authors["Marin Preda"], Genre = genres["Roman romanesc"],
                    Description = "Viata unei familii din Campia Dunarii, surprinsa in anii in care lumea satului incepe sa se schimbe." },
            new() { Title = "Ultima noapte de dragoste, intaia noapte de razboi", Year = 1930, Price = 40m, Author = authors["Camil Petrescu"], Genre = genres["Roman romanesc"],
                    Description = "Un ofiter analizeaza obsesiv gelozia care il macina, inainte ca razboiul sa-i schimbe perspectiva." },
            new() { Title = "Padurea spanzuratilor", Year = 1922, Price = 39m, Author = authors["Liviu Rebreanu"], Genre = genres["Roman romanesc"],
                    Description = "Un ofiter prins intre datorie si constiinta in timpul Primului Razboi Mondial." },
            new() { Title = "Craii de Curtea-Veche", Year = 1929, Price = 36m, Author = authors["Mateiu Caragiale"], Genre = genres["Roman romanesc"],
                    Description = "Trei boemi ratacesc prin Bucurestiul decadent, intr-o proza rafinata si misterioasa." },
            new() { Title = "Mara", Year = 1894, Price = 34m, Author = authors["Ioan Slavici"], Genre = genres["Roman romanesc"],
                    Description = "O vaduva intreprinzatoare isi creste copiii intr-un oras de granita, cu socoteli si sacrificii." },
            new() { Title = "Amintiri din copilarie", Year = 1892, Price = 28m, Author = authors["Ion Creanga"], Genre = genres["Nuvela"],
                    Description = "Nazbatiile unui copil dintr-un sat moldovenesc, povestite cu umor si nostalgie." },
            new() { Title = "Moara cu noroc", Year = 1881, Price = 26m, Author = authors["Ioan Slavici"], Genre = genres["Nuvela"],
                    Description = "Un carciumar ambitios se lasa atras de un om periculos, iar dorinta de castig il schimba." },
            new() { Title = "Luceafarul si alte poezii", Year = 1883, Price = 30m, Author = authors["Mihai Eminescu"], Genre = genres["Poezie"],
                    Description = "O selectie din lirica eminesciana, de la meditatie filozofica la poezia de dragoste." },
            new() { Title = "Plumb", Year = 1916, Price = 24m, Author = authors["George Bacovia"], Genre = genres["Poezie"],
                    Description = "Poeme ale cenusiului si ale ploii, despre singuratate si apasarea orasului de provincie." },
            new() { Title = "Cuvinte potrivite", Year = 1927, Price = 27m, Author = authors["Tudor Arghezi"], Genre = genres["Poezie"],
                    Description = "Poezie care cauta frumusetea in lucrurile aspre si intrebari despre credinta." },
            new() { Title = "Fundatia", Year = 1951, Price = 44m, Author = authors["Isaac Asimov"], Genre = genres["SF"],
                    Description = "Un matematician prevede caderea unui imperiu galactic si pune la cale un plan pe o mie de ani." },
            new() { Title = "Dune", Year = 1965, Price = 55m, Author = authors["Frank Herbert"], Genre = genres["SF"],
                    Description = "Pe o planeta desertica, controlul unei resurse rare decide soarta unui imperiu." },
            new() { Title = "Solaris", Year = 1961, Price = 41m, Author = authors["Stanislaw Lem"], Genre = genres["SF"],
                    Description = "Cercetatorii unei statii spatiale incearca sa inteleaga un ocean care pare sa gandeasca." },
            new() { Title = "Neuromancer", Year = 1984, Price = 43m, Author = authors["William Gibson"], Genre = genres["SF"],
                    Description = "Un hacker decazut primeste o ultima misiune intr-o lume dominata de corporatii si retele." },
            new() { Title = "Mana stanga a intunericului", Year = 1969, Price = 42m, Author = authors["Ursula K. Le Guin"], Genre = genres["SF"],
                    Description = "Un trimis pe o planeta inghetata invata sa inteleaga o societate fara genuri fixe." },
            new() { Title = "Hobbitul", Year = 1937, Price = 39m, Author = authors["J.R.R. Tolkien"], Genre = genres["Fantasy"],
                    Description = "Un hobbit comod pleaca, fara voia lui, intr-o aventura cu pitici si un dragon." },
            new() { Title = "Numele vantului", Year = 2007, Price = 52m, Author = authors["Patrick Rothfuss"], Genre = genres["Fantasy"],
                    Description = "Un erou legendar isi povesteste singur adevarata viata, de la copilarie la academia de magie." },
            new() { Title = "Un vrajitor din Terramare", Year = 1968, Price = 37m, Author = authors["Ursula K. Le Guin"], Genre = genres["Fantasy"],
                    Description = "Un tanar vrajitor elibereaza o umbra din greseala si trebuie sa o infrunte." },
            new() { Title = "Culoarea magiei", Year = 1983, Price = 35m, Author = authors["Terry Pratchett"], Genre = genres["Fantasy"],
                    Description = "Un vrajitor nepriceput insoteste primul turist din Lumea Disc, intr-o parodie plina de umor." },
            new() { Title = "Crima din Orient Express", Year = 1934, Price = 33m, Author = authors["Agatha Christie"], Genre = genres["Politist"],
                    Description = "Un detectiv celebru investigheaza o crima comisa intr-un tren blocat de zapada." },
            new() { Title = "Cainele din Baskerville", Year = 1902, Price = 29m, Author = authors["Arthur Conan Doyle"], Genre = genres["Politist"],
                    Description = "O legenda de familie si un caine misterios pun la incercare logica unui detectiv." },
            new() { Title = "Numele trandafirului", Year = 1980, Price = 49m, Author = authors["Umberto Eco"], Genre = genres["Politist"],
                    Description = "Intr-o manastire medievala, un calugar investigheaza morti legate de o biblioteca secreta." },
            new() { Title = "Fata cu un tatuaj de dragon", Year = 2005, Price = 46m, Author = authors["Stieg Larsson"], Genre = genres["Politist"],
                    Description = "Un jurnalist si o hackerita cerceteaza disparitia unei tinere de acum patruzeci de ani." },
            new() { Title = "Clean Code", Year = 2008, Price = 189m, Author = authors["Robert C. Martin"], Genre = genres["Programare"],
                    Description = "Principii si exemple pentru cod lizibil, usor de testat si de intretinut." },
            new() { Title = "The Pragmatic Programmer", Year = 1999, Price = 175m, Author = authors["David Thomas"], Genre = genres["Programare"],
                    Description = "Obiceiuri si tehnici practice pentru programatori care vor sa-si perfectioneze meseria." },
            new() { Title = "Designing Data-Intensive Applications", Year = 2017, Price = 210m, Author = authors["Martin Kleppmann"], Genre = genres["Programare"],
                    Description = "Cum functioneaza bazele de date, replicarea si sistemele distribuite din spatele aplicatiilor moderne." },
            new() { Title = "C# in Depth", Year = 2019, Price = 195m, Author = authors["Jon Skeet"], Genre = genres["Programare"],
                    Description = "O incursiune detaliata in evolutia limbajului C# si in felul in care functioneaza intern." },
            new() { Title = "Domain-Driven Design", Year = 2003, Price = 220m, Author = authors["Eric Evans"], Genre = genres["Programare"],
                    Description = "Cum modelam software-ul complex in jurul limbajului si regulilor domeniului de business." },
            new() { Title = "Sapiens", Year = 2011, Price = 58m, Author = authors["Yuval Noah Harari"], Genre = genres["Istorie si eseu"],
                    Description = "O istorie a speciei umane, de la vanatorii-culegatori la revolutiile stiintifice." },
            new() { Title = "Arme, germeni si otel", Year = 1997, Price = 62m, Author = authors["Jared Diamond"], Genre = genres["Istorie si eseu"],
                    Description = "De ce unele societati au dominat altele? Un raspuns din geografie, biologie si istorie." },
            new() { Title = "Istoria critica a romanilor", Year = 1997, Price = 47m, Author = authors["Lucian Boia"], Genre = genres["Istorie si eseu"],
                    Description = "O analiza a felului in care miturile istorice au modelat constiinta nationala." },
            new() { Title = "Jurnalul fericirii", Year = 1991, Price = 54m, Author = authors["Nicolae Steinhardt"], Genre = genres["Istorie si eseu"],
                    Description = "Marturia unui intelectual despre detentia politica si despre transformarea sa interioara." },
            new() { Title = "Carte noua, fara evaluari", Year = 2021, Price = 39m, Author = authors["Ana Exemplu"], Genre = genres["Istorie si eseu"],
                    Description = "Eseu fictiv folosit ca exemplu de carte recenta, fara evaluari suficiente (pentru discutia cold-start)." },
            new() { Title = "1984", Year = 1949, Price = 37m, Author = authors["George Orwell"], Genre = genres["Clasic universal"],
                    Description = "Intr-un stat totalitar, un functionar incearca sa-si pastreze libertatea de a gandi." },
            new() { Title = "Mandrie si prejudecata", Year = 1813, Price = 31m, Author = authors["Jane Austen"], Genre = genres["Clasic universal"],
                    Description = "O tanara inteligenta si un aristocrat orgolios isi depasesc primele impresii." },
            new() { Title = "Crima si pedeapsa", Year = 1866, Price = 44m, Author = authors["Feodor Dostoievski"], Genre = genres["Clasic universal"],
                    Description = "Un student sarac comite o crima si se confrunta apoi cu propria constiinta." },
        };
        foreach (var book in books)
        {
            context.Book.Add(book);
            context.SaveChanges();
        }

        var publishers = new[] { new Publisher { Name = "Polirom" }, new Publisher { Name = "Humanitas" },
                                 new Publisher { Name = "Nemira" }, new Publisher { Name = "Art" } };
        var rnd = new Random(7);
        foreach (var book in books)
            book.Publishers.Add(publishers[rnd.Next(publishers.Length)]);

        var customers = Enumerable.Range(1, 20).Select(i => new Customer
        {
            Name = $"Cititor {i}",
            Adress = $"Str. Bibliotecii nr. {i}",
            BirthDate = new DateTime(1980 + i, 1 + i % 12, 1 + i % 27)
        }).ToList();
        context.Customer.AddRange(customers);

        for (int i = 0; i < 300; i++)
            context.Order.Add(new Order
            {
                Customer = customers[rnd.Next(customers.Count)],
                Book = books[rnd.Next(books.Count)],
                OrderDate = DateTime.Today.AddDays(-rnd.Next(1, 365))
            });

        context.SaveChanges();
    }
}
