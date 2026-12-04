using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Knihovna
{
	internal class Program
	{
		struct Kniha
		{
			public string jmenoKnih;
		}

		static List<Kniha> knihovnaList = new List<Kniha>();
		private static string volba;

		static void Main(string[] args)
		{
			do
			{
				Console.WriteLine("---KNIHOVNA---");
				Console.WriteLine("1 - Přidat knihu");
				Console.WriteLine("2 - Odebrat knihu");
				Console.WriteLine("3 - Vypsat knihy");
				Console.WriteLine("4 - Konec programu");
				Console.WriteLine(" ");

				Console.Write("Vyber možnost: ");
				volba = Console.ReadLine();

				switch (volba)
				{
					case "1":
						PridejKnihu();
						break;
					case "2":
						OdeberKnihu();
						break;
					case "3":
						VypisKnihy();
						break;
					case "4":
						break;
					default:
						Console.WriteLine("Neplatná volba, zkuste to znovu.\n");
						break;
				}

			} while (volba != "4");
		}

		public static void PridejKnihu()
		{
			int pocetPridanychKnih = 0;
			bool platnyVstup = false;

			do
			{
				Console.Write("Kolik knih chcete přidat: ");
				string vstup = Console.ReadLine();

				if (int.TryParse(vstup, out pocetPridanychKnih) && pocetPridanychKnih > 0)
				{
					platnyVstup = true;
				}
				else
				{
					Console.WriteLine("Zadejte platné celé číslo větší než 0.");
				}
			} while (!platnyVstup);

			for (int i = 0; i < pocetPridanychKnih; i++)
			{
				Console.WriteLine($"Přidávání {i + 1}. knihy: ");

				Kniha prozatimniKniha = new Kniha();
				Console.Write($"Jméno {i + 1}. knihy: ");
				prozatimniKniha.jmenoKnih = Console.ReadLine();

				if (!string.IsNullOrWhiteSpace(prozatimniKniha.jmenoKnih))
				{
					knihovnaList.Add(prozatimniKniha);
				}
				else
				{
					Console.WriteLine("Název knihy nemůže být prázdný. Zkuste to znovu pro tuto knihu.");
					i--;
				}
			}
			Console.WriteLine();
		}

		public static void VypisKnihy()
		{
			if (knihovnaList.Count == 0)
			{
				Console.WriteLine("Knihovna je prázdná.\n");
				return;
			}

			Console.WriteLine("Seznam knih:");
			for (int i = 0; i < knihovnaList.Count; i++)
			{
				Console.WriteLine($"{i + 1}. Kniha: {knihovnaList[i].jmenoKnih}");
			}
			Console.WriteLine(" ");
		}

		public static void OdeberKnihu()
		{
			if (knihovnaList.Count == 0)
			{
				Console.WriteLine("Nelze odebírat, knihovna je prázdná.\n");
				return;
			}

			int pocetOdebrani = 0;
			bool platnyVstup = false;

			do
			{
				Console.Write("Kolik knih chcete ODEBRAT: ");
				string vstup = Console.ReadLine();

				if (int.TryParse(vstup, out pocetOdebrani) && pocetOdebrani > 0 && pocetOdebrani <= knihovnaList.Count)
				{
					platnyVstup = true;
				}
				else
				{
					Console.WriteLine($"Zadejte platné číslo od 1 do {knihovnaList.Count}.");
				}
			} while (!platnyVstup);

			VypisKnihy();

			for (int i = 0; i < pocetOdebrani; i++)
			{
				bool knihaNalezena = false;

				do
				{
					Console.Write($"Kniha {i + 1} k odebrání: ");
					string knihaNaOdebrani = Console.ReadLine();

					for (int j = 0; j < knihovnaList.Count; j++)
					{
						if (knihaNaOdebrani == knihovnaList[j].jmenoKnih)
						{
							knihovnaList.RemoveAt(j);
							knihaNalezena = true;
							Console.WriteLine($"Kniha '{knihaNaOdebrani}' byla odebrána.");
							break;
						}
					}

					if (!knihaNalezena)
					{
						Console.WriteLine("Kniha nebyla nalezena. Zkuste to znovu.");
					}

				} while (!knihaNalezena);
			}
			Console.WriteLine();
		}
	}
}