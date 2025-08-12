namespace ConsoleApp33
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SavingAccount savingAccount = new SavingAccount(10, "qnb", "this is a qnb bank", 100, 100);
            CurrentAccount currentAccount = new CurrentAccount(11, "alhly", "this is a alhly bank", 200, 200);
            List<BankAccount> bankAccounts = new List<BankAccount>();
            foreach (var bankAccount in bankAccounts)
            {
                Console.WriteLine(bankAccount.showdetails());
                Console.WriteLine(bankAccount.CalculateInterest());
            }
        }
    }
}
