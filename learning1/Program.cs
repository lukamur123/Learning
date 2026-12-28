


internal class Program
{
    class Account
    {
        public string AccountNumber;
        public string Currency;
        public  decimal Balance;
        public static List<Account> accounts = new List<Account>();
        public static void deposit(string accountNumber, decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }
            foreach (var account in accounts)
            {
                if (account.AccountNumber == accountNumber)
                {
                    account.Balance += amount;
                    Console.WriteLine($"Deposited {amount} {account.Currency} to account {account.AccountNumber}. New balance: {account.Balance} {account.Currency}");

                }
            }
        }
        public static void withdraw(string accountNumber, decimal amount)
            {
                if (amount <= 0)
                {
                    throw new ArgumentException("Amount must be greater than zero.");
                }
                foreach (var account in accounts)
                {
                    if (account.AccountNumber == accountNumber)
                    {
                        if (account.Balance >= amount)
                        {
                            account.Balance -= amount;
                            Console.WriteLine($"Withdrew {amount} {account.Currency} from account {account.AccountNumber}. New balance: {account.Balance} {account.Currency}");
                        }
                        else
                        {
                            Console.WriteLine($"Insufficient funds in account {account.AccountNumber}. Current balance: {account.Balance} {account.Currency}");
                        }
                    }
                }
        }
        public static void transfer(string fromAccountNumber, string toAccountNumber, decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }
            bool foundFromAccount = false;


            foreach (var fromaccount in accounts) { 
                if (fromaccount.AccountNumber == fromAccountNumber)
                {
                    foundFromAccount = true;
                    if (fromaccount.Balance >= amount)
                    {
                        foreach (var toaccount in accounts)
                        {

                            if (toaccount.AccountNumber == toAccountNumber)
                            {
                                if (fromaccount.Currency != toaccount.Currency)
                                {
                                    Console.WriteLine($"Cannot transfer between accounts with different currencies: {fromaccount.Currency} and {toaccount.Currency}");
                                    return;
                                }
                                fromaccount.Balance -= amount;
                                toaccount.Balance += amount;
                                Console.WriteLine($"Transferred {amount} {fromaccount.Currency} from account {fromaccount.AccountNumber} to account {toaccount.AccountNumber}. New balance: {fromaccount.Balance} {fromaccount.Currency}");
                                break;
                            }
                            
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Insufficient funds in account {fromaccount.AccountNumber}. Current balance: {fromaccount.Balance} {fromaccount.Currency}");
                    }
                   
                }
                
            }
            if (!foundFromAccount)
            {
                Console.WriteLine($"From account {fromAccountNumber} not found.");
            }
        }
        

    }
    class Client
    {
        public string Name;
        public string Surname;
        public string PersonalNumber;
      
        public List<Account> Accounts = new List<Account>();
    }
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Account acc1 = new Account();
        acc1.AccountNumber = "GE29NB0000000101904917";
        acc1.Currency = "GEL";
        acc1.Balance = 100m;

        Account acc2 = new Account();
        acc2.AccountNumber = "GE89BG0000000123456789";
        acc2.Currency = "GEL";
        acc2.Balance = 200m;

        Account.accounts.Add(acc1);
        Account.accounts.Add(acc2);

        Client client1 = new Client();
        client1.Name = "გიორგი";
        client1.Surname = "ბერიძე";
        client1.PersonalNumber = "01024012345";
        client1.Accounts.Add(acc1);

        Client client2 = new Client();
        client2.Name = "ნინო";
        client2.Surname = "კაპანაძე";
        client2.PersonalNumber = "01024098765";
        client2.Accounts.Add(acc2);

        Console.WriteLine($"{client1.Name} {client1.Surname} | ბალანსი: {acc1.Balance} {acc1.Currency}");
        Console.WriteLine($"{client2.Name} {client2.Surname} | ბალანსი: {acc2.Balance} {acc2.Currency}");
        Console.WriteLine();

        Account.deposit(acc1.AccountNumber, 50m);

        Account.withdraw(acc2.AccountNumber, 40m);

        Account.transfer(acc1.AccountNumber, acc2.AccountNumber, 30m);

        Console.WriteLine();
        Console.WriteLine($"საბოლოო ბალანსი ({client1.Name}): {acc1.Balance} {acc1.Currency}");
        Console.WriteLine($"საბოლოო ბალანსი ({client2.Name}): {acc2.Balance} {acc2.Currency}");
    }
}
    
    