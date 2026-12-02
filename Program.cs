namespace GameShop;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. gameNames
        2. gamePrices
        3. stockAmounts
    
    Remplir ces tableaux avec des informations pour 4 jeux
    Afficher chaque jeu, leur prix et les quantités en stock
    Demander à l'utilisateur quel jeu il souhaite acheter
    Lui demander ensuite combien il souhaite de copies du jeu
    Vérifier le stock et l'argent du joueur pour finaliser l'achat
    Une fois l'achat effectué, afficher le montant total dépensé et le nouveau stock restant du jeu concerné
    Quand il y a un problème (pas assez d'argent ou de stock), afficher un message d'erreur
*/
class Program
{
    static void Main(string[] args)
    {
        string[] gameNames = { "Lethal company", "GTA IV", "Sea of thieves", "Baldur's gate" };
        int[] gamePrices = { 15, 80, 40, 60 };
        int[] stockAmounts = { 100, 1000, 150, 400 };
        int PlayerMoney = 200;
        for (int i = 0; i < gameNames.Length; i++)
        {
            Console.WriteLine(stockAmounts[i] + " Unit | " +  gameNames[i] + " " + gamePrices[i] + " $");
        }
        Console.WriteLine("Quel jeu voulez-vous acheter?");
        string choix = Console.ReadLine();
        Console.WriteLine("Et quelle quantité?");
        int quantité = Convert.ToInt32(Console.ReadLine());
        if (choix == "Lethal company")
        {
            if (quantité < 100)
            {
                if (PlayerMoney > quantité * gamePrices[0])
                {
                    Console.WriteLine("Vous avez acheté " + quantité + " Lethal company pour " + quantité * gamePrices[0]);
                } else Console.WriteLine("Vous n'avez pas assez d'argent !");
            } else Console.WriteLine("Il n'y a pas assez d'exemplaire !");
        }
    }
}