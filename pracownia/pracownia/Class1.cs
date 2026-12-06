namespace Pracownia
{
    public class Pracownik
    {
        public string Imie {  get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public string Osiagniecie { get; set; }

        public Pracownik(string imie, string nazwisko, int wiek, string osiagniecie)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Wiek = wiek;
            Osiagniecie = osiagniecie;
        }
    }

}