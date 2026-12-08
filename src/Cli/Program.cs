
using Core;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

EnvironmentReport report = EnvironmentInfo.Collect();

Console.WriteLine("CrossApp – інформація про середовище");
Console.WriteLine("Студент: Масікевич Володимир Андрійович");
Console.WriteLine("Група: ФЕІ-31");
Console.WriteLine(new string('-', 52));

Console.WriteLine($"ОС              : {report.OsDescription}");
Console.WriteLine($"Runtime         : {report.FrameworkDescription}");
Console.WriteLine($"Архітектура     : {report.ProcessArchitecture}");
Console.WriteLine($"RID (визначено) : {report.DetectedRid}");
Console.WriteLine($"RID (від .NET)  : {report.ReportedRid}");
Console.WriteLine($"Каталог         : {report.BaseDirectory}");

Console.WriteLine(new string('-', 52));
Console.WriteLine("Предметна область: Замовлення");
