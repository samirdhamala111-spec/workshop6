using System;
using System.Collections.Generic;
using System.Linq;

class CashierSales
{
	public string CashierName { get; set; }
	public double Sales { get; set; }
}

class Applicant
{
	public string Name { get; set; }
	public int Age { get; set; }
}

class Music
{
	public string Title { get; set; }
	public int DurationSeconds { get; set; }
}

class Program
{
	static void Main()
	{
		List<CashierSales> sales = new List<CashierSales>
		{
			new CashierSales { CashierName = "A", Sales = 5000 },
			new CashierSales { CashierName = "B", Sales = 7000 },
			new CashierSales { CashierName = "C", Sales = 3000 }
		};

		int totalCashiers = sales.Count();
		double totalSales = sales.Sum(s => s.Sales);
		double highest = sales.Max(s => s.Sales);
		double lowest = sales.Min(s => s.Sales);
		double average = sales.Average(s => s.Sales);

		Console.WriteLine(totalCashiers);
		Console.WriteLine(totalSales);
		Console.WriteLine(highest);
		Console.WriteLine(lowest);
		Console.WriteLine(average);

		List<Applicant> applicants = new List<Applicant>
		{
			new Applicant { Name = "Ram", Age = 17 },
			new Applicant { Name = "Hari", Age = 20 },
			new Applicant { Name = "Sita", Age = 16 }
		};

		bool anyUnder18 = applicants.Any(a => a.Age < 18);
		bool allAbove16 = applicants.All(a => a.Age > 16);

		Console.WriteLine(anyUnder18);
		Console.WriteLine(allAbove16);

		List<Music> songs = new List<Music>
		{
			new Music { Title = "Song1", DurationSeconds = 200 },
			new Music { Title = "Song2", DurationSeconds = 150 },
			new Music { Title = "Song3", DurationSeconds = 300 },
			new Music { Title = "Song4", DurationSeconds = 420 }
		};

		var firstSong = songs.First();
		var lastSong = songs.Last();
		var firstAbove4Min = songs.First(s => s.DurationSeconds > 240);
		var safeSong = songs.FirstOrDefault(s => s.DurationSeconds > 600);

		Console.WriteLine(firstSong.Title);
		Console.WriteLine(lastSong.Title);
		Console.WriteLine(firstAbove4Min.Title);
		Console.WriteLine(safeSong?.Title ?? "No song found");
	}
}