// See https://aka.ms/new-console-template for more information
using Core;
using Core.Contracts;
using Core.Entities;
using Persistence;
using System.Globalization;
using System.IO;
using System.IO.Enumeration;

Console.WriteLine("Import Examinations, Patients and Doctors");
await RecreateDatabaseAsync();
await ImportDoctorsAsync();
await ImportExaminationsAsync();
await ReadImportedDataAsync();

Console.WriteLine("Done. Press a key to exit ...");
Console.ReadKey();

async Task ImportExaminationsAsync()
{
    await using var uow = new UnitOfWork();
    var files = Directory.GetFiles("ImportData\\Examinations", "*.csv");
    foreach(var file in files)
    {
        var examination = await Core.ImportController.ReadExaminationFromCsvAsync(file,uow);
        await uow.Examinations.AddAsync(examination);
    }
    await uow.SaveChangesAsync();
}

async Task ImportDoctorsAsync()
{
    await using var uow = new UnitOfWork();
    var lines = await File.ReadAllLinesAsync("ImportData\\doctors.csv");
    var doctors = lines
        .Skip(1)
        .Select(d => d.Split(";"))
        .Select(d => new Doctor { Name = d[0] })
        .ToList();
    await uow.Doctors.AddRangeAsync(doctors);
    await uow.SaveChangesAsync();
}

async Task ReadImportedDataAsync()
{
    await using var uow = new UnitOfWork();
   
    int nrDoctors = await uow.Doctors.CountAsync();
    int nrExaminations = await uow.Examinations.CountAsync();
    int nrPatients = await uow.Patients.CountAsync();

    Console.WriteLine($" {nrDoctors} doctors stored in DB");
    Console.WriteLine($" {nrExaminations} examinations stored in DB");
    Console.WriteLine($" {nrPatients} patients stored in DB");
}

static async Task RecreateDatabaseAsync()
{
    await using var uow = new UnitOfWork();
    Console.WriteLine("Deleting database ...");
    await uow.DeleteDatabaseAsync();

    Console.WriteLine("Recreating and migrating database ...");
    await uow.MigrateDatabaseAsync();
}
