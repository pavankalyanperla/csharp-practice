// See https://aka.ms/new-console-template for more information
class BankAccount{
	public string AccountNumber{get; set;}
	public string AccountHolder{get; set;}
	public double balance{get; set;}
	
	public BankAccount(string accNo, string accName, double balance){
		AccountNumber = accNo;
		AccountHolder = accName;
		this.balance = balance;
	}
}

class BankAccountUtility{
	public List<BankAccount> _accounts;

    public BankAccountUtility(List<BankAccount> accounts)
    {
        _accounts = accounts;
    }
	
	public List<BankAccount> GetHighBalanceAccounts(double amount)
	{
		
		List<BankAccount> result = new List<BankAccount>();
		foreach(var v in _accounts)
        {
            if(v.balance > amount)
            {
                result.Add(v);
            }
        }

        return result;

	}
	public double CalculateTotalBalance()
	{
        double result = 0;
        foreach(var a in _accounts)
        {
            result += a.balance;
        }

        return result;
	}
	public void WithdrawAmount(string accountNumber, double amount)
	{
        BankAccount targetAccount = null;

        foreach(var acc in _accounts)
        {
            if(acc.AccountNumber == accountNumber)
            {
                targetAccount = acc;
                break;
            }
        }
        if(targetAccount == null)
        {
            throw new AccountNotFoundException("No account found");
        }
        if(targetAccount.balance < amount)
        {
            throw new InsufficientFundsException("Low Balance");
        }
        
        targetAccount.balance -= amount;
        
        Console.WriteLine("Withdraw Successful");
	}
}

class Program
{
	static void Main(){
        List<BankAccount> accList = new();
        for(int i=0; i<2; i++)
        {
            string accNo = Console.ReadLine();
            string accName = Console.ReadLine();
            double balance = Double.Parse(Console.ReadLine());

            BankAccount b = new(accNo, accName, balance);
            accList.Add(b);
        }
        BankAccountUtility bu = new(accList);
        

        

        while (true)
        {try{
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter account number");
                    string accNo = Console.ReadLine();
                    Console.WriteLine("Enter withdrawal amount");
                    double amount = Double.Parse(Console.ReadLine());
                    bu.WithdrawAmount(accNo, amount);
                    break;
                
                


                
                default:
                    Console.WriteLine("over");
                    break;
            }}
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
	
	
	
	}
}