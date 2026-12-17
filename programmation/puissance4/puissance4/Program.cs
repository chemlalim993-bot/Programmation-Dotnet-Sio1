namespace ConsoleAppPuissance4
{
    internal class Program
    {
        
        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                Console.WriteLine("+---+---+---+---+---+---+---+");
                Console.Write("|  ");

                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    Console.Write(PlayerToChar(tab[i, j]));
                    Console.Write("|  ");

                }
                Console.WriteLine();
            }
            Console.WriteLine("+---+---+---+---+---+---+---+");
            Console.WriteLine("  1   2   3   4   5   6   7");

        }

        // Passe au joueur suivant
        static int NextPlayer(int player)
        {
            if (player == 1)
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }

        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'X';
            }
            else if (player == 2)
            {
                return 'O';
            }
            else
            {
                return ' ';
            }
        }
        static void NewGame(int[,] tab)
        {

            for (int i = 0; i < tab.GetLength(0); i++)
            {

                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }

            }
        }
        // Renvoie vrai si une colonne est pleine
        static bool IsFull(int[,] tab, int colonne)
        {
            bool result;
            if (tab[0, colonne] != 0)
            {
                result = true;
            }
            else
            {
                result = false;
            }
            return result;
        }

        // Ajoute un pion du joueur -player- dans la colonne -colonne- du jeu
        static void PlayColumn(int[,] tab, int colonne, int player)
        {
            for (int i = tab.GetLength(0) - 1; i >= 0; i--)
            {
                if (tab[i, colonne] == 0)
                {
                    tab[i, colonne] = player;
                    break;
                }
            }
        }
        static bool VerticalAlign(int[,] gameTab)
        {
            for (int j = 0; j < gameTab.GetLength(1); j++)
            {
                int compteurJ1 = 0;
                int compteurJ2 = 0;

                for (int i = 0; i < gameTab.GetLength(0); i++)
                {
                    if (gameTab[i, j] == 1)
                    {
                        compteurJ1++;
                        compteurJ2 = 0;
                    }
                    else if (gameTab[i, j] == 2)
                    {
                        compteurJ2++;
                        compteurJ1 = 0;
                    }
                    else
                    {
                        compteurJ1 = 0;
                        compteurJ2 = 0;
                    }

                    if (compteurJ1 == 4 || compteurJ2 == 4)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool HorizontalAlign(int[,] gameTab)
        {
            for (int i = 0; i < gameTab.GetLength(0); i++)
            {
                int compteurJ1 = 0;
                int compteurJ2 = 0;

                for (int j = 0; j < gameTab.GetLength(1); j++)
                {
                    if (gameTab[i, j] == 1)
                    {
                        compteurJ1++;
                        compteurJ2 = 0;
                    }
                    else if (gameTab[i, j] == 2)
                    {
                        compteurJ2++;
                        compteurJ1 = 0;
                    }
                    else
                    {
                        compteurJ1 = 0;
                        compteurJ2 = 0;
                    }

                    if (compteurJ1 == 4 || compteurJ2 == 4)
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            int player = 1;
            int numcolonne;

            NewGame(gameTab);
            do
            {
                player = NextPlayer(player);
                DisplayGame(gameTab);
                Console.WriteLine($"joueur {player} : Choisissez une colonne (1-7) : ");
                numcolonne = Convert.ToInt32(Console.ReadLine()) - 1;


                while (numcolonne < 0 || numcolonne > 6 || IsFull(gameTab, numcolonne))
                {
                    Console.WriteLine($"La colonne {player} est pleine. Choisissez une autre colonne.");
                    numcolonne = Convert.ToInt32(Console.ReadLine()) - 1;
                }

                PlayColumn(gameTab, numcolonne, player);
                Console.Clear();
                DisplayGame(gameTab);

            } 
            while (!VerticalAlign(gameTab) && !HorizontalAlign(gameTab));

            Console.WriteLine($"Le joueur {player} a gagné !"); 
        } 
    }
}

