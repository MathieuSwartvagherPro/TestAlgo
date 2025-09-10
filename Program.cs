// See https://aka.ms/new-console-template for more information
using TestStagiaire;

Console.WriteLine("Hello");

//List<???> listForm = new List<???>(); //à compléter avec le type de la liste

//créer un contexte de saisie menu 1 ajouter un cercle 2 ajouter un carré 3 ajouter un rectangle 4 afficher les aires 5 quitter et de saisir les paramètres des formes
int choix = 0;
do
{
    Console.WriteLine("\n\nMenu :");
    Console.WriteLine("1. Ajouter un cercle");
    Console.WriteLine("2. Ajouter un carré");
    Console.WriteLine("3. Ajouter un rectangle");
    Console.WriteLine("4. Afficher les aires");
    Console.WriteLine("5. Quitter");
    Console.Write("Choix : ");
    choix = Convert.ToInt32(Console.ReadLine());
    switch (choix)
    {
        case 1:
           
            break;

        case 2:
            
            break;

        case 3:
            
            break;

        case 4:
           
            break;

        case 5:
            Console.WriteLine("Au revoir !");
            break;

        default:
            Console.WriteLine("Choix invalide");
            break;
    }
} while (choix != 5);