using System;
using System.Collections;

namespace UsageCollections
{
    class Program
    {
        static void Main(string[] args)
        {
            SortedList liste = new SortedList();

            Console.WriteLine("Combien d'étudiants voulez-vous saisir ?");
            int n = int.Parse(Console.ReadLine());

            // ==== SAISIE DES ÉTUDIANTS ====
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"\n--- Étudiant {i} ---");

                Console.Write("Numéro d'ordre (NO) : ");
                int no = int.Parse(Console.ReadLine());

                Console.Write("Prénom : ");
                string prenom = Console.ReadLine();

                Console.Write("Nom : ");
                string nom = Console.ReadLine();

                Console.Write("Note de Contrôle Continu : ");
                double cc = double.Parse(Console.ReadLine());

                Console.Write("Note du Devoir : ");
                double devoir = double.Parse(Console.ReadLine());

                Etudiant e = new Etudiant
                {
                    NO = no,
                    Prenom = prenom,
                    Nom = nom,
                    NoteCC = cc,
                    NoteDevoir = devoir
                };

                liste.Add(no, e);
            }

            // ==== CALCUL MOYENNE DE LA CLASSE ====
            double sommeClasse = 0;
            foreach (DictionaryEntry item in liste)
            {
                Etudiant et = (Etudiant)item.Value;
                sommeClasse += et.Moyenne;
            }
            double moyenneClasse = sommeClasse / liste.Count;

            Console.WriteLine("\nAppuyez sur Entrée pour continuer vers l'affichage...");
            Console.ReadLine();


            // ==== CHOIX PAGINATION ====
            int lignesParPage = 5;
            Console.WriteLine("\nCombien de lignes par page (5 à 15) ?");
            int choix = int.Parse(Console.ReadLine());
            if (choix >= 5 && choix <= 15)
                lignesParPage = choix;

            int page = 1;
            int totalPages = (int)Math.Ceiling(liste.Count / (double)lignesParPage);

            // ==== AFFICHAGE AVEC PAGINATION ====
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"===== PAGE {page}/{totalPages} =====\n");

                int start = (page - 1) * lignesParPage;
                int end = Math.Min(start + lignesParPage, liste.Count);

                for (int i = start; i < end; i++)
                {
                    Etudiant et = (Etudiant)liste.GetByIndex(i);

                    Console.WriteLine(
                        $"NO: {et.NO} | {et.Prenom} {et.Nom} | CC: {et.NoteCC} | " +
                        $"Devoir: {et.NoteDevoir} | Moyenne: {et.Moyenne:F2} | " +
                        $"Moyenne Classe: {moyenneClasse:F2}");
                }

                Console.WriteLine("\n----------------------------------------");
                Console.WriteLine("Options :");
                Console.WriteLine("[S] Page suivante");
                Console.WriteLine("[P] Page précédente");
                Console.WriteLine("[Q] Quitter");

                Console.Write("Votre choix : ");
                string option = Console.ReadLine().ToUpper();

                if (option == "S" && page < totalPages) page++;
                else if (option == "P" && page > 1) page--;
                else if (option == "Q") break;
            }
        }
    }
}
