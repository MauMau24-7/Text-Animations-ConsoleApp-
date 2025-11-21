using System;

char character1 = '#';
char character2 = '*';
int position1 = 0;
int position2 = Console.WindowWidth - 1;
int movement = 1;
int colorIndex = 0;
int oldPosition = 0;
string Sponsor = "Presented by: Depresso Espresso – Sadness in every sip.";
string tryAgain;
bool positive = true;
bool blink = false;

ConsoleColor[] rainbowColors =
{
    ConsoleColor.Red,
    ConsoleColor.Yellow,
    ConsoleColor.Green,
    ConsoleColor.Cyan,
    ConsoleColor.Blue,
    ConsoleColor.Magenta,
    ConsoleColor.DarkRed,
    ConsoleColor.DarkYellow,
    ConsoleColor.DarkGreen,
    ConsoleColor.DarkCyan,
    ConsoleColor.DarkBlue,
    ConsoleColor.DarkMagenta
};

while (true)
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.White;

    Console.Write("What character would you like to use?: ");
    try
    {
        character1 = Convert.ToChar(Console.ReadLine());
    }
    catch (Exception e)
    {
        Console.WriteLine("That was more than one character...");
    }

    Console.WriteLine();
    Console.WriteLine("What Animation would you like to see?:");
    Console.WriteLine("\t1. Ping Pong");
    Console.WriteLine("\t2. Rainbow (Color)");
    Console.WriteLine("\t3. Ping Pong 2");
    Console.WriteLine("\t4. Moving Line");
    Console.WriteLine("\t5. The Sponsor #AD");
    Console.WriteLine("\t6. Rainbow 2 (Color)");
    Console.WriteLine();
    Console.WriteLine("\t(Use the Spacebar to stop the Animation)");

    switch (Console.ReadLine())
    {
        case "1":
            Console.CursorVisible = false;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGreen;

            while (true)
            {
                Console.WriteLine("".PadLeft(position1, ' ') + character1);   // Moves character1 to the right based on the int of position1
            
                if (!positive)
                {
                    position1 -= movement;

                    if (position1 <= 0)
                    {
                        positive = true;
                        position1 = 0;
                    }
                }
                else if (positive)
                {
                    position1 += movement;

                    if (position1 >= Console.WindowWidth - 1)
                    {
                        positive = false;
                        position1 = Console.WindowWidth - 1;
                    }
                }

                Thread.Sleep(100);

                if (stopLoop())
                {
                    break;
                }
            }

            break;

        case "2":
            Console.CursorVisible = false;
            Console.Clear();
            while (true)
            {
                Console.ForegroundColor = rainbowColors[colorIndex];

                Console.WriteLine(character1);
                colorIndex++;
            
                if (colorIndex >= rainbowColors.Length)
                {
                    colorIndex = 0;
                }

                Thread.Sleep(100);
                //Console.WriteLine(colorIndex);
                //Thread.Sleep(100);

                if (stopLoop())
                {
                    break;
                }
            }

            break;

        case "3":
            Console.WriteLine("What 2nd character would you like to use?: ");
            character2 = Convert.ToChar(Console.ReadLine());

            Console.CursorVisible = false;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGreen;

            while (true)
            {

                Console.WriteLine("".PadLeft(position1, ' ') + character1 + "".PadRight(position2 - position1 - 1, ' ') + character2);   // Moves the character to the right based on the int of position

                if (!positive)
                {
                    position1 -= movement;
                    position2 += movement;

                    if (position1 <= 0)
                    {
                        positive = true;
                        position1 = 0;
                        position2 = Console.WindowWidth - 1;
                    }
                }
                else if (positive)
                {
                    position1 += movement;
                    position2 -= movement;

                    if (position1 + movement >= position2 - movement)
                    {
                        positive = false;
                    }
                }

                Thread.Sleep(100);

                if (stopLoop())
                {
                    break;
                }
            }

            break;

        case "4":
            movement = 1;
            position2 = Console.WindowWidth - 1;

            Console.Clear();
            Console.CursorVisible = false;

            Console.WriteLine("".PadRight(position2 - position1, '*'));
            while (true)
            {
                position2 = Console.WindowWidth - 1;
                Console.ForegroundColor = ConsoleColor.White;       // To make the stars white
                Console.SetCursorPosition(oldPosition, 0);
                Console.WriteLine("*");
                Console.ForegroundColor = ConsoleColor.DarkGreen;   // And the character dark green
                Console.SetCursorPosition(position1, 0);
                Console.WriteLine(character1);

                if (!positive)
                {
                    oldPosition = position1;
                    position1 -= movement;

                    if (position1 <= 0)
                    {
                        positive = true;
                    }
                }
                else if (positive)
                {
                    oldPosition = position1;
                    position1 += movement;

                    if (position1 + 1 == position2)
                    {
                        positive = false;
                    }
                }
                Thread.Sleep(100);

                if (stopLoop())
                {
                    break;
                }
            }

            break;

        case "5":
            position2 = Console.WindowWidth;

            Console.Clear();
            Console.CursorVisible = false;

            while (true)
            {
                Console.SetCursorPosition(0, Console.WindowHeight / 2);
                blink = !blink;

                Console.ForegroundColor = blink ? ConsoleColor.Cyan : ConsoleColor.Magenta;

                if (position2 >= 0)
                {
                    string output = "".PadLeft(position2) + Sponsor;
                    if (output.Length > Console.WindowWidth)
                        output = output.Substring(0, Console.WindowWidth);
                    Console.Write(output.PadRight(Console.WindowWidth));
                }
                else
                {
                    int visibleLength = Sponsor.Length + position2;
                    if (visibleLength > 0)
                    {
                        string output = Sponsor.Substring(-position2, visibleLength);
                        if (output.Length > Console.WindowWidth)
                            output = output.Substring(0, Console.WindowWidth);
                        Console.Write(output.PadRight(Console.WindowWidth));
                    }
                    else
                    {
                        Console.Write(new string(' ', Console.WindowWidth));
                    }
                }

                position2--;

                if (position2 < -Sponsor.Length)
                    position2 = Console.WindowWidth;

                Thread.Sleep(100);

                if (stopLoop())
                {
                    break;
                }
            }

            break;

        case "6":
            Console.CursorVisible = false;
            Console.Clear();
            while (true)
            {
                Console.ForegroundColor = rainbowColors[colorIndex];

                Console.WriteLine(character1 + "".PadRight(Console.WindowWidth - 1, character1));
                colorIndex++;

                if (colorIndex >= rainbowColors.Length)
                {
                    colorIndex = 0;
                }

                Thread.Sleep(100);
                //Console.WriteLine(colorIndex);
                //Thread.Sleep(100);

                if (stopLoop())
                {
                    break;
                }
            }

            break;

        default:
            Console.WriteLine("This was not a valid input");
            break;

    }

    Console.Clear();
    Console.ForegroundColor = ConsoleColor.White;
    Console.CursorVisible = true;
    Console.WriteLine("Do you want to try something else? (Y/N)");

    tryAgain = Console.ReadLine().ToUpper();

    if (tryAgain != "Y")
    {
        break;
    }

    position1 = 0;
    position2 = Console.WindowWidth - 1;
    positive = true;
}

Console.Clear();
Console.WriteLine("Thanks for using my little program :D");

Console.ReadKey();

static bool stopLoop()
{
    if (Console.KeyAvailable)
    {
        var key = Console.ReadKey(true);

        if (key.Key == ConsoleKey.Spacebar)
        {
            return true;
        }
    }
    return false;
}


    