class Program
{
	static void Main(string[] args)
	{
		List<string> funkcjeTV = new List<string> { "Odbior", "Internet", "Duza ilosc programow" };
		UrzadzenieElektroniczne urzadzenie = new UrzadzenieElektroniczne("Telewizor","OLED","LG",2024,"Telewizor OLED",funkcjeTV,5000,128,"instrukcja.pdf");
		urzadzenie.Wlacz();
		urzadzenie.Ustawienia();
		urzadzenie.Wylacz();
		urzadzenie.Napraw();
	}
}