using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Project_part_B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            Band band = null;
            Concert concert = null;
            List<Goer> goers = new List<Goer>();

            while (true)
            {

                Console.WriteLine("\n-------- Меню гурту, що виступає --------\n");
                Console.WriteLine("[1]  - Створити профіль гурту");
                Console.WriteLine("[2]  - Саунд-чек");
                Console.WriteLine("[3]  - Розпочати концерт");
                Console.WriteLine("[4]  - Переглянути інформацію про гурт");
                Console.WriteLine();

                Console.WriteLine("------- Меню організатора концерта -------\n");
                Console.WriteLine("[5]  - Створити концерт");
                Console.WriteLine("[6]  - Переглянути інформацію про концерт");
                Console.WriteLine();

                Console.WriteLine("-------------- Меню глядача --------------\n");
                Console.WriteLine("[7]  - Створити профіль глядача");
                Console.WriteLine("[8]  - Купити квиток");
                Console.WriteLine("[9]  - Повернути квиток");
                Console.WriteLine("[10] - Переглянути інформацію про глядача");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Для повернення в меню введіть '0'");
                Console.WriteLine();

                try
                {
                    Console.Write("Ваш вибір: ");
                    int choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {

                        case 1:
                            string name = GetInput("Введіть назву гурту: ");
                            if (name == "0")
                            {
                                break;
                            }
                            string genre = GetInput("Введіть жанр гурту: ");
                            band = new Band(name, genre);
                            Console.WriteLine("Гурт успішно створено!\n");
                            break;


                        case 2:
                            CheckBandIsNull(band);
                            CheckConcertIsNull(concert);
                            band.SoundCheck();
                            if (band.IsChecked == true)                            
                                Console.WriteLine("Гурт готовий до виступу!\n");                            
                            else                            
                                Console.WriteLine("Гурт не пройшов саунд-чек.\n");                            
                            break;


                        case 3:
                            CheckBandIsNull(band);
                            bool play = band.PlayConcert();
                            if (play)
                                Console.WriteLine("Концерт розпочато!\n");
                            else
                                Console.WriteLine("Гурт не готовий до виступу. Саунд-чек не пройдено.\n");
                            break;


                        case 4:
                            CheckBandIsNull(band);
                            GetInfo(band);
                            break;


                        case 5:
                            CheckBandIsNull(band);
                            Console.Write("Введіть назву гурту, що буде виступати: ");
                            string bandName = Console.ReadLine();
                            if (bandName != band.Name)
                            {
                                Console.WriteLine("Гурт з такою назвою не знайдено.\n");
                                break;
                            }
                            Console.Write("Введіть дату проведення концерту (dd.mm.yyyy): ");
                            string date = Console.ReadLine();
                            Console.Write("Введіть час проведення концерту (hh:mm): ");
                            string time = Console.ReadLine();
                            Console.Write("Введіть ціну квитка: ");
                            int ticketPrice = int.Parse(Console.ReadLine());
                            Console.Write("Введіть кількість квитків: ");
                            int ticketQuantity = int.Parse(Console.ReadLine());
                            concert = new Concert(band, date, time, ticketPrice, ticketQuantity);
                            Console.WriteLine("Концерт успішно створено!\n");
                            break;


                        case 6:
                            CheckConcertIsNull(concert);
                            GetInfo(concert);
                            break;


                        case 7:
                            CheckConcertIsNull(concert);
                            Console.WriteLine("[1] - Створити профіль дитини (знижка 50%)");
                            Console.WriteLine("[2] - Створити профіль дорослого");
                            Console.WriteLine("[3] - Створити профіль пенсіонера (знижка 30%)");
                            Console.Write("Ваш вибір: ");
                            int goerChoice = int.Parse(Console.ReadLine());
                            Console.Write("Введіть ім'я глядача: ");
                            string goerName = Console.ReadLine();
                            Console.Write("Введіть вік глядача: ");
                            int goerAge = int.Parse(Console.ReadLine());

                            try
                            {
                                switch (goerChoice)
                                {
                                    case 1:
                                        Goer childGoer = new Child(goerName, goerAge);
                                        goers.Add(childGoer);
                                        break;
                                    case 2:
                                        Goer adultGoer = new Adult(goerName, goerAge);
                                        goers.Add(adultGoer);
                                        break;
                                    case 3:
                                        Goer pensionerGoer = new Pensioner(goerName, goerAge);
                                        goers.Add(pensionerGoer);
                                        break;
                                    default:
                                        Console.WriteLine("Невірний вибір типу глядача.");
                                        break;
                                }
                                Console.WriteLine("Профіль глядача успішно додано!\n");
                                break;
                            }
                            catch (ArgumentOutOfRangeException ex)
                            {
                                Console.WriteLine(ex.Message);
                                break;
                            }


                        case 8:
                            CheckConcertIsNull(concert);
                            Console.Write("Необхідно авторизуватись. Введіть ім'я: ");
                            string buyerName = Console.ReadLine();
                            Goer buyer = goers.Find(g => g.Name == buyerName);
                            if (buyer == null)
                            {
                                Console.WriteLine("Профіль з таким ім'ям не знайдено.\n");
                                break;
                            }
                            bool ticketBought = buyer.BuyTicket(concert);
                            if (ticketBought)
                            {
                                Console.WriteLine("Квиток успішно куплено!\n");
                            }
                            else
                            {
                                Console.WriteLine("Не вдалося купити квиток.\n");
                            }
                            break;


                        case 9:
                            CheckConcertIsNull(concert);
                            Console.Write("Необхідно авторизуватись. Введіть ім'я: ");
                            string returnerName = Console.ReadLine();
                            Goer returner = goers.Find(g => g.Name == returnerName);
                            if (returner == null)
                            {
                                Console.WriteLine("Профіль з таким ім'ям не знайдено.\n");
                                break;
                            }
                            bool ticketReturned = returner.ReturnTicket(concert);
                            if (ticketReturned)
                            {
                                Console.WriteLine("Квиток успішно повернено!\n");
                            }
                            else
                            {
                                Console.WriteLine("Не вдалося повернути квиток.\n");
                            }
                            break;


                        case 10:
                            Console.Write("Необхідно авторизуватись. Введіть ім'я: ");
                            string infoName = Console.ReadLine();
                            Goer infoGoer = goers.Find(g => g.Name == infoName);
                            if (infoGoer == null)
                            {
                                Console.WriteLine("Профіль з таким ім'ям не знайдено.\n");
                                break;
                            }
                            GetInfo(infoGoer);
                            break;


                        default:
                            Console.WriteLine("Невірний вибір. Будь ласка, спробуйте ще раз.");
                            break;
                    }

                    

                }
                catch (BackToMenuException)
                {
                    Console.Clear();
                }
                catch (FormatException)
                {
                    Console.WriteLine("Невірний формат!");
                }
                catch(ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }

        }

            public static void GetInfo(IInformable obj)
            {
                Console.WriteLine(obj.GetInfo());
            }

            public static void CheckBandIsNull(Band band)
            {
                if (band == null)
                {
                    throw new ArgumentNullException(null, "Спочатку створіть профіль групи.\n"); 
                }
            }

        public static void CheckConcertIsNull(Concert concert)
        {
            if (concert == null)
            {
                throw new ArgumentNullException(null, "Спочатку створіть концерт.\n");
            }
        }

        public static string GetInput(string prompt)
        {
            Console.Write(prompt); 
            string input = Console.ReadLine();

            if (input == "0")
            {
                throw new BackToMenuException();
            }
            if (input == "")
                throw new FormatException("Порожный рядок!");

            return input;
        }





    }
    }

