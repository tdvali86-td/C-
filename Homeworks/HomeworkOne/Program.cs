using System.Security.Cryptography;

namespace HomeworkOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //სავარჯიშო №1 — კალკულატორი

            //შექმენით პროგრამა, რომელიც:
            //•	მიიღებს მომხმარებლისგან ორ რიცხვს.
            //•	შეკრებს ამ რიცხვებს.
            //•	გამოაკლებს ერთმანეთს.
            //•	გაამრავლებს ერთმანეთს.
            //•	გაყოფს პირველ რიცხვს მეორეზე.
            //დაბეჭდეთ ყველა შედეგი ეკრანზე.
            //გამოიყენეთ: +, -, *, /.

                       

            Console.Write("Enter first number: ");
            int firstNumber = int.Parse(Console.ReadLine());
            
            Console.Write("Enter second number: ");
            int secondNumber = int.Parse(Console.ReadLine());

            Console.WriteLine(firstNumber + secondNumber);
            Console.WriteLine(firstNumber - secondNumber);
            Console.WriteLine(firstNumber * secondNumber);
            Console.WriteLine(firstNumber / secondNumber);


            //სავარჯიშო №2 — ლუწი თუ კენტი?
            //მარტივი
            //შექმენით პროგრამა, რომელიც მომხმარებლისგან მიიღებს ერთ მთელ რიცხვს და შეამოწმებს, არის თუ არა ის ლუწი ან კენტი.
            //თუ რიცხვი ლუწია, დაბეჭდეთ Even.
            //თუ კენტია, დაბეჭდეთ Odd.
            //გამოიყენეთ: %, if-else, ==.

            Console.Write("Please Enter a number: ");
            if (int.Parse(Console.ReadLine()) % 2 == 0)
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }



            //სავარჯიშო №3 — სრულწლოვანების შემოწმება
            //მარტივი
            //შექმენით პროგრამა, რომელიც მომხმარებელს შეეკითხება ასაკს.
            //•	თუ ასაკი 18 ან მეტია, დაბეჭდეთ You are an adult.
            //•	სხვა შემთხვევაში დაბეჭდეთ You are a minor.
            //გამოიყენეთ: if-else, >=.


            Console.Write("Please Enter your age: ");
            if (int.Parse(Console.ReadLine()) >= 18)
            {
                Console.WriteLine("You are an adult.");
            }
            else
            {
                Console.WriteLine("You are a minor.");
            }


            //სავარჯიშო №4 — სამი რიცხვიდან უდიდესის პოვნა
            //საშუალო
            //მომხმარებელმა უნდა შეიყვანოს სამი რიცხვი.
            //პროგრამამ უნდა განსაზღვროს, რომელი რიცხვია ყველაზე დიდი და დაბეჭდოს მისი მნიშვნელობა.
            //გამოიყენეთ: if-else if-else, >.


            Console.Write("Enter first number: ");
            int numberFirst = int.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            int numberSecond = int.Parse(Console.ReadLine());
            Console.Write("Enter third number: ");
            int numberThird = int.Parse(Console.ReadLine());



            if (numberFirst >= numberSecond && numberFirst >= numberThird)
                Console.WriteLine($"Largest number is: {numberFirst}");
            else if (numberSecond >= numberFirst && numberSecond >= numberThird)
                Console.WriteLine($"Largest number is: {numberSecond}");
            else Console.WriteLine($"Largest number is: {numberThird}");



            //სავარჯიშო №5 — სტუდენტის შეფასება
            //საშუალო
            //შექმენით პროგრამა, რომელიც მიიღებს სტუდენტის ქულას 0 - დან 100 - მდე.
            //განსაზღვრეთ შეფასება შემდეგი წესებით:
            //ქულა შეფასება
            //90 - 100  A
            //80 - 89   B
            //70 - 79   C
            //50 - 69   D
            //0 - 49    F
            //თუ მომხმარებელმა შეიყვანა 0 - ზე ნაკლები ან 100 - ზე მეტი რიცხვი, დაბეჭდეთ Invalid score.
            //გამოიყენეთ: if-else if-else, შედარების ოპერატორები.


            int score;

            Console.Write("Please Enter your score: ");
            score = int.Parse(Console.ReadLine());

            if (score >= 90 && score <= 100)
                Console.WriteLine("Congrats, you got an A!");
            else if (score >= 80 && score <= 89)
                Console.WriteLine("Not bad, you got a B!");
            else if (score >= 70 && score <= 79)
                Console.WriteLine("Could've been better, you got a C!");
            else if (score >= 50 && score <= 69)
                Console.WriteLine("You barely passed it, you got a D!");
            else if (score >= 0 && score <= 49)
                Console.WriteLine("What happened?! You got an F!");
            else Console.WriteLine("You entered an invalid score! Try again!");



            //სავარჯიშო №6 — ფასდაკლების სისტემა
            //საშუალო
            //წარმოიდგინეთ, რომ გაქვთ ონლაინ მაღაზია.
            //მომხმარებელმა უნდა შეიყვანოს:
            //•	პროდუქტის ფასი.
            //•	არის თუ არა VIP მომხმარებელი(true ან false).
            //ფასდაკლების წესები:
            //•	თუ მომხმარებელი VIP - ია, მიიღოს 20 % -იანი ფასდაკლება.
            //•	თუ VIP არ არის, მაგრამ პროდუქტის ფასი 100 ლარზე მეტია, მიიღოს 10 % -იანი ფასდაკლება.
            //•	სხვა შემთხვევაში ფასდაკლება არ ეკუთვნის.
            //დაბეჭდეთ საბოლოო გადასახდელი თანხა.
            //გამოიყენეთ: if-else if-else, && ან შესაბამისი ლოგიკა, არითმეტიკული ოპერატორები.


            int price;
            bool isVip;
            

            Console.Write("Please Enter the product price: ");
            price = int.Parse(Console.ReadLine());

            Console.WriteLine("Are you a VIP member? (true or false)");
            isVip = bool.Parse(Console.ReadLine());

            int discount = price * 20 / 100;
            int productPrice = price * 90 / 100;

            if (isVip)
                Console.WriteLine($"Congrats! You got a 20% discount. Your final price is: {price - discount}");
            else if (price > 100)
                Console.WriteLine($"You got a 10% discount. Your final price is: {productPrice}");
            else
                Console.WriteLine("No discount available.");



            //სავარჯიშო №7 — მარტივი ავტორიზაციის სისტემა
            //საშუალო
            //შექმენით მარტივი ავტორიზაციის პროგრამა.
            //წინასწარ განსაზღვრეთ:
            //•	Username: admin
            //•	Password: 12345
            //მომხმარებელმა უნდა შეიყვანოს სახელი და პაროლი.
            //•	თუ ორივე სწორია, დაბეჭდეთ Login successful.
            //•	თუ რომელიმე არასწორია, დაბეჭდეთ Invalid username or password.
            //გამოიყენეთ: if-else, &&, ==.




            string username = "admin";
            string password = "12345";

            Console.Write("Please Enter your username: ");
            string userInput = Console.ReadLine();
            Console.Write("Please Enter your password: ");
            string passwordInput = Console.ReadLine();

            if 
                (username == userInput && password == passwordInput)
                Console.WriteLine("You logged in successfully");

            else Console.WriteLine("Invalid username or password, please try again");






            // სავარჯიშო №8 — კვირის დღეები
            //საშუალო
            //შექმენით პროგრამა, რომელიც მომხმარებლისგან მიიღებს რიცხვს 1 - დან 7 - მდე.
            //პროგრამამ switch კონსტრუქციის გამოყენებით უნდა დაბეჭდოს შესაბამისი კვირის დღე.
            //რიცხვი დღე
            //1   Monday
            //2   Tuesday
            //3   Wednesday
            //4   Thursday
            //5   Friday
            //6   Saturday
            //7   Sunday
            //სხვა ნებისმიერი რიცხვის შემთხვევაში დაბეჭდეთ Invalid day.
            //გამოიყენეთ: switch, case, break, default.


            string day;
            int dayNumber;

            Console.Write("Please write a number from 1 to 7: ");
            dayNumber = int.Parse(Console.ReadLine());

          switch (dayNumber)
            {
                case 1:
                    day = "Monday";
                    break;
                case 2:
                    day = "Tuesday";
                    break;
                case 3:
                    day = "Wednesday";
                    break;
                case 4:
                    day = "Thursday";
                    break;
                case 5:
                    day = "Friday";
                    break;
                case 6:
                    day = "Saturday";
                    break;
                case 7:
                    day = "Sunday";
                    break;
                default:
                    day = "Invalid day.";
                    break;
            }
            Console.WriteLine(day);




            //სავარჯიშო №9 — მარტივი საბანკო სისტემა
            //რთული
            //წარმოიდგინეთ, რომ ქმნით მარტივ საბანკო პროგრამას.
            //მომხმარებლის ანგარიშზე თავდაპირველად არის 1000 ლარი.
            //პროგრამამ მომხმარებელს უნდა შესთავაზოს სამი მოქმედება:
            //1.ბალანსის ნახვა.
            //2.თანხის შეტანა.
            //3.თანხის გამოტანა.
            //მოთხოვნები:
            //•	ბალანსის ნახვისას დაბეჭდეთ არსებული თანხა.
            //•	თანხის შეტანისას გაზარდეთ ბალანსი.
            //•	თანხის გამოტანისას შეამოწმეთ, აქვს თუ არა მომხმარებელს საკმარისი თანხა.
            //•	თუ თანხა არასაკმარისია, დაბეჭდეთ Insufficient balance.
            //•	თუ მომხმარებელი შეიყვანს არასწორ მოქმედებას, დაბეჭდეთ Invalid operation.
            //გამოიყენეთ: switch, if-else, +=, -=, >=.



            int totalBalance = 1000;
            int operation;
            int depositAmount;
            int withdrawAmount;
            Console.Write("Please choose an operation: \n1. Check your balance \n2. Deposit \n3. Withdraw: \n");
            operation = int.Parse(Console.ReadLine());
            if (operation == 1)
            {
                Console.WriteLine($"Choose operation: {operation}\nYour balance is: {totalBalance}");
            }
            else if (operation == 2)
            {
                Console.Write($"Choose operation: {operation}\nPlease enter the amount you want to deposit: ");
                depositAmount = int.Parse(Console.ReadLine());
                totalBalance += depositAmount;
                Console.WriteLine($"Your new balance is: {totalBalance}");
            }
            else if (operation == 3)
            {
                Console.Write($"Choose operation: {operation}\nPlease enter the amount you want to withdraw: ");
                withdrawAmount = int.Parse(Console.ReadLine());
                if (withdrawAmount <= totalBalance)
                {
                    totalBalance -= withdrawAmount;
                    Console.WriteLine($"Your new balance is: {totalBalance}");
                }
                else
                {
                    Console.WriteLine("Insufficient balance.");
                }
            }
            else
            {
                Console.WriteLine("Invalid operation."); 
            }


            //სავარჯიშო №10 — კინოთეატრის ბილეთების სისტემა
            //რთული
            //შექმენით კინოთეატრის ბილეთების ფასის გამოთვლის პროგრამა.
            //მომხმარებელმა უნდა შეიყვანოს:
            //•	ასაკი.
            //•	არის თუ არა სტუდენტი (true ან false).
            //•	ფილმის საწყისი ფასი — 20 ლარი.
            //ფასდაკლების წესები:
            //•	0-დან 6 წლამდე — ბილეთი უფასოა.
            //•	7-დან 17 წლამდე — 50%-იანი ფასდაკლება.
            //•	18 წლის ან მეტი ასაკის სტუდენტი — 20%-იანი ფასდაკლება.
            //•	დანარჩენ შემთხვევებში — სრული ფასი.
            //დამატებითი მოთხოვნები:
            //•	ასაკი არ უნდა იყოს უარყოფითი.
            //•	არასწორი ასაკის შემთხვევაში დაბეჭდეთ Invalid age.
            //•	საბოლოოდ დაბეჭდეთ გადასახდელი თანხა.
            //გამოიყენეთ: if-else if-else, &&, შედარების ოპერატორები, არითმეტიკული ოპერატორები.


            int age;
            bool isStudent;
            int moviePrice = 20;

            Console.Write("Please enter your age: ");
            age = int.Parse(Console.ReadLine());

            if (age < 0)
            {
                Console.WriteLine("Invalid age.");
            }
            else if (age >= 0 && age <= 6)
            {
                Console.WriteLine("The ticket is free. Final price: 0 GEL");
            }
            else if (age >= 7 && age <= 17)
            {
                Console.WriteLine($"You got a 50% discount. Your final price is: {moviePrice / 2} GEL");
            }
            else
            {
                Console.Write("Are you a student? (true or false): ");
                isStudent = bool.Parse(Console.ReadLine());

                if (isStudent)
                {
                    Console.WriteLine($"You got a 20% discount. Your final price is: {moviePrice * 80 / 100} GEL");
                }
                else
                {
                    Console.WriteLine($"Your final price is: {moviePrice} GEL");
                }
            }


        }





    }
}
