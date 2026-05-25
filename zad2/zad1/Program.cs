using System;
class Program {
    static void Main() {
    string[] klucz = File.ReadAllText("klucz.txt").Split(" ");
    string[] linie = File.ReadAllLines("odpowiedzi.txt");
    double srednia = 0;
    double najlepszy = 0;
    double najgorszy = 100;
    foreach(string linia in linie)
        {
            string[] odpowiedzi = linia.Split(" ");
            int punkty = 0;
            for(int i = 0; i < klucz.Length; i++){
                if(odpowiedzi[i+2] == klucz[i]){
                    punkty++;
                }
            }
            double procent = (double)punkty / klucz.Length*100;
            srednia += procent;
            if(procent > najlepszy){
                najlepszy = procent;
            }
            if(procent < najgorszy){
                najgorszy = procent;
            }
            File.AppendAllText("wyniki.txt", odpowiedzi[0] + " " + odpowiedzi[1] + " " + procent + "%\n");
        }
        srednia /= linie.Length;
        Console.WriteLine("Oto statystyki:");
        Console.WriteLine("Srednia: " + srednia + "%");
        Console.WriteLine("Najlepszy wynik: " + najlepszy + "%");
        Console.WriteLine("Najgorszy wynik: " + najgorszy + "%");
        File.AppendAllText("wyniki.txt", "Srednia: " + srednia + "%\nNajlepszy wynik: " + najlepszy + "%\nNajgorszy wynik: " + najgorszy + "%\n");
    }
}