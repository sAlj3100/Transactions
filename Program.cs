namespace Transacton 

{
    public enum MenuOption{
        Withdraw,
        Deposit,
        Transfer,
        Print,
        Quit
    }
    public class Program
    {
        public static MenuOption ReadUserOption(){
            string input;
            int option;
            string heading;

            heading = "Account Options";

            Console.WriteLine($"{heading}");
            Console.WriteLine(new string('-',heading.Length));
            Console.WriteLine("Enter 1 to Withdraw, 2 to Deposit, 3 to Transfer, 4 to Print your details, 5 to Quit.");
            do{
                Console.Write("Enter an option [1-5]: ");
                input = Console.ReadLine();
                try{
                    option = Convert.ToInt32(input);
                }catch{
                    option = -1;
                    Console.WriteLine("Enter a number, 1-5. ");
                }
            } while(option < 1 || option > 5);
            return (MenuOption)(option - 1);
        }
        public static void Main()
        {            
            MenuOption selection;
            Account myAccount = new Account("Sargon's Account", 12345);
            Account jakeAccount = new Account("Jake's Account", 200000);
            do{
                selection = ReadUserOption();
                switch(selection){
                    case MenuOption.Deposit:
                        DoDeposit(myAccount);
                        break;

                    case MenuOption.Withdraw:
                        DoWithdraw(myAccount);
                        break;

                    case MenuOption.Transfer:
                        DoTransfer(myAccount, jakeAccount);
                        break;

                    case MenuOption.Print:
                        DoPrint(myAccount);
                        break;

                    case MenuOption.Quit:  
                        break;  
                }
            }while(selection != MenuOption.Quit);
        }
        /// Attempt to make a valid deposit.
        /// In: Account and user input. 
        /// Attempt to make a valid deposit.
        public static void DoDeposit(Account account){
            decimal depositAmount;
            do{
                Console.WriteLine("Enter an amount to deposit: ");
                string userInput = Console.ReadLine();
                try{
                    depositAmount= Convert.ToDecimal(userInput);
                    DepositTransaction transaction = new DepositTransaction(account, depositAmount);
                    transaction.Execute();
                    transaction.Print();
                    break;
                }catch (Exception ex){
                    Console.WriteLine($"Transaction failed. {ex.Message}");
                }
            }while(true);
        }
        /// Does Withdrawals
        /// Attempts to make a valid withdrawal to input account.>
        /// Prints an outcome dependent message.
        public static void DoWithdraw(Account account){
            decimal withdrawAmount;
            do{
                Console.WriteLine("Enter an amount to withdraw: ");
                string userInput = Console.ReadLine();
                try{
                    withdrawAmount = Convert.ToDecimal(userInput);
                    WithdrawTransaction transaction = new WithdrawTransaction(account, withdrawAmount);
                    transaction.Execute();
                    transaction.Print();
                    break;
                }catch (Exception ex){
                    Console.WriteLine($"Transaction failed. {ex.Message}");
                }
            }while(true);
        }
        public static void DoPrint(Account account){
            account.Print();
        }
        public static void DoTransfer(Account toAccount, Account fromAccount){
            decimal transferAmount;
            do{    
                Console.WriteLine("Enter the amount you would like to transfer: ");
                string userInput = Console.ReadLine();
                try{
                    transferAmount = Convert.ToInt32(userInput);
                    TransferTransaction transfer = new TransferTransaction(toAccount, fromAccount, transferAmount);
                    transfer.Execute();
                    transfer.Print();
                    break;
                    
                }catch (Exception ex){
                    Console.WriteLine($"Transaction failed. {ex.Message}");
                }
            }while(true);                     
        }
    }
}