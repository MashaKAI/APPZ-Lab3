using BLL.DTO;
using BLL.Interfaces;
using BLL.Services;
using DAL.EF;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace PL;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Apply migrations automatically on startup
        using (var context = new ContentLibraryContext())
        {
            context.Database.Migrate();
        }

        using var uow = new UnitOfWork("Data Source=content_library.db");
        IStorageService storageService = new StorageService(uow);
        IContentService contentService = new ContentService(uow);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Бібліотека контенту ===");
            Console.WriteLine("1. Управління сховищами (Storages)");
            Console.WriteLine("2. Управління контентом (Content Items)");
            Console.WriteLine("3. Пошук контенту");
            Console.WriteLine("0. Вихід");
            Console.Write("Виберіть опцію: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ManageStorages(storageService);
                    break;
                case "2":
                    ManageContent(contentService, storageService);
                    break;
                case "3":
                    SearchContent(contentService);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невірний вибір. Натисніть Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    static void ManageStorages(IStorageService storageService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- Сховища ---");
            Console.WriteLine("1. Показати всі сховища");
            Console.WriteLine("2. Додати сховище");
            Console.WriteLine("3. Видалити сховище");
            Console.WriteLine("0. Назад");
            Console.Write("Опція: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    var storages = storageService.GetAllStorages();
                    foreach (var s in storages)
                    {
                        Console.WriteLine($"ID: {s.Id} | Назва: {s.Name} | Локація: {s.Location}");
                    }
                    Console.ReadLine();
                    break;
                case "2":
                    Console.Write("Назва сховища: ");
                    var name = Console.ReadLine();
                    Console.Write("Локація: ");
                    var loc = Console.ReadLine();
                    storageService.AddStorage(new StorageDTO { Name = name!, Location = loc! });
                    break;
                case "3":
                    Console.Write("ID сховища для видалення: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                        storageService.DeleteStorage(id);
                    break;
                case "0":
                    return;
            }
        }
    }

    static void ManageContent(IContentService contentService, IStorageService storageService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- Контент ---");
            Console.WriteLine("1. Показати весь контент");
            Console.WriteLine("2. Додати контент");
            Console.WriteLine("3. Видалити контент");
            Console.WriteLine("0. Назад");
            Console.Write("Опція: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    var items = contentService.GetAllContentItems();
                    foreach (var c in items)
                    {
                        Console.WriteLine($"ID: {c.Id} | Назва: {c.Title} | Формат: {c.Format} | Сховище: {c.StorageName} (ID: {c.StorageId})");
                    }
                    Console.ReadLine();
                    break;
                case "2":
                    Console.Write("Назва: ");
                    var title = Console.ReadLine();
                    Console.Write("Опис: ");
                    var desc = Console.ReadLine();
                    Console.WriteLine("Формат (0-Book, 1-Document, 2-Video, 3-Audio): ");
                    if (Enum.TryParse(Console.ReadLine(), out ContentFormat format))
                    {
                        Console.WriteLine("Доступні сховища:");
                        foreach (var s in storageService.GetAllStorages())
                            Console.WriteLine($" - {s.Id}: {s.Name}");
                        Console.Write("ID сховища: ");
                        if (int.TryParse(Console.ReadLine(), out int storageId))
                        {
                            contentService.AddContentItem(new ContentItemDTO
                            {
                                Title = title!,
                                Description = desc!,
                                Format = format,
                                StorageId = storageId
                            });
                        }
                    }
                    break;
                case "3":
                    Console.Write("ID контенту для видалення: ");
                    if (int.TryParse(Console.ReadLine(), out int cid))
                        contentService.DeleteContentItem(cid);
                    break;
                case "0":
                    return;
            }
        }
    }

    static void SearchContent(IContentService contentService)
    {
        Console.Clear();
        Console.WriteLine("--- Пошук контенту ---");
        Console.WriteLine("1. За назвою");
        Console.WriteLine("2. За форматом");
        Console.Write("Опція: ");
        
        var choice = Console.ReadLine();
        IEnumerable<ContentItemDTO> results = new List<ContentItemDTO>();

        if (choice == "1")
        {
            Console.Write("Введіть назву: ");
            var title = Console.ReadLine();
            results = contentService.SearchByTitle(title!);
        }
        else if (choice == "2")
        {
            Console.Write("Введіть формат (0-Book, 1-Document, 2-Video, 3-Audio): ");
            if (Enum.TryParse(Console.ReadLine(), out ContentFormat format))
            {
                results = contentService.SearchByFormat(format);
            }
        }

        Console.WriteLine("\nРезультати пошуку:");
        foreach (var c in results)
        {
            Console.WriteLine($"ID: {c.Id} | Назва: {c.Title} | Формат: {c.Format} | Сховище: {c.StorageName} (ID: {c.StorageId})");
        }
        Console.ReadLine();
    }
}
