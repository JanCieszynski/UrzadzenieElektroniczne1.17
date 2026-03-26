using System;
using System.Collections.Generic;
using System.Text;


    internal class UrzadzenieElektroniczne
    {
	public string nazwa;
	public string model;
	public string producent;
	public int rok_produkcji;
	public string opis;
	public List<string> funkcje;
	public double cena;
	public int gwarancja;
	public string instrukcja_obslugi;
	private bool dzialajace;
	private bool sprawne;

	public UrzadzenieElektroniczne(string nazwa, string model, string producent, int rok_produkcji, string opis,
								   List<string> funkcje, double cena, int gwarancja, string instrukcja_obslugi)
	{
		this.nazwa = nazwa;
		this.model = model;
		this.producent = producent;
		this.rok_produkcji = rok_produkcji;
		this.opis = opis;
		this.funkcje = funkcje;
		this.cena = cena;
		this.gwarancja = gwarancja;
		this.instrukcja_obslugi = instrukcja_obslugi;
		dzialajace = false;
		sprawne = true;
	}

	public void Wlacz()
	{
			dzialajace = true;
			Console.WriteLine("Urzadzenie zostalo wlaczone");
	}

	public void Wylacz()
	{
		dzialajace = false;
		Console.WriteLine("Urzadzenie zostalo wylaczone");
	}

	public void Ustawienia()
	{
		Console.WriteLine("Ustawienia urzadzenia");
	}

	public void Napraw()
	{
		sprawne = true;
		Console.WriteLine("Urzadzenie zostalo naprawione");
	}
}
