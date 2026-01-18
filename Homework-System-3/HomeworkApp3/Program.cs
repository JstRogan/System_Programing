using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HomeworkApp3.Contexts;
using Microsoft.EntityFrameworkCore;


class ConsoleApp
{
    static void Main(string[] args)
    {
        using (var db = new UniversityContext())
        {
            db.Database.EnsureCreated();
        }

        InsertStudentSync("Raul");
        DisplayStudentsSync();

        InsertStudentAsync("Elvin").GetAwaiter().GetResult();
        DisplayStudentsAsync().GetAwaiter().GetResult();
    }
    
    static void InsertStudentSync(string studentName)
    {
        Console.WriteLine($"[Sync] Adding student on Thread {Thread.CurrentThread.ManagedThreadId}");
        Task.Run(() =>
        {
            using (var db = new UniversityContext())
            {
                db.Students.Add(new Student { Name = studentName });
                db.SaveChanges();
                Console.WriteLine($"[Sync] Task complete on Thread {Thread.CurrentThread.ManagedThreadId}");
            }
        }).GetAwaiter().GetResult();
    }

    static void DisplayStudentsSync()
    {
        Console.WriteLine($"[Sync] Reading students on Thread {Thread.CurrentThread.ManagedThreadId}");
        var studentList = Task.Run(() =>
        {
            using (var db = new UniversityContext())
            {
                Console.WriteLine($"[Sync] Reading Task on Thread {Thread.CurrentThread.ManagedThreadId}");
                return db.Students.ToList();
            }
        }).GetAwaiter().GetResult();

        foreach (var s in studentList)
        {
            Console.WriteLine($"Record: ID={s.Id}, Name={s.Name}");
        }
    }

    static async Task InsertStudentAsync(string studentName)
    {
        Console.WriteLine($"[Async] Adding student on Thread {Thread.CurrentThread.ManagedThreadId}");
        using (var db = new UniversityContext())
        {
            db.Students.Add(new Student { Name = studentName });
            await db.SaveChangesAsync();
        }
        Console.WriteLine($"[Async] Add complete on Thread {Thread.CurrentThread.ManagedThreadId}");
    }

    static async Task DisplayStudentsAsync()
    {
        Console.WriteLine($"[Async] Reading students on Thread {Thread.CurrentThread.ManagedThreadId}");
        using (var db = new UniversityContext())
        {
            var studentList = await db.Students.ToListAsync();
            Console.WriteLine($"[Async] Read complete on Thread {Thread.CurrentThread.ManagedThreadId}");
            foreach (var s in studentList)
            {
                Console.WriteLine($"Record: ID={s.Id}, Name={s.Name}");
            }
        }
    }
}
