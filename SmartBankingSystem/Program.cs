using SmartBankingSystem.Exceptions;
using SmartBankingSystem.Services;

namespace SmartBankingSystem
{
    public class Program
    {
        public static void Main()
        {
            AccountServices accountServices = new AccountServices();    // object required to call methods in the Services class
            while (true)
            {
                Console.WriteLine(" 1.Create Account  2.Deposit Money  3.Withdraw Money " +
                    " 4.Transfer Money  5.View Account Details  6.View Transaction History  7.Exit");
                Console.WriteLine("Enter Choice");
                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": // ask for name + aacount type + initial deposit 
                                  // generate unique account 
                            Console.WriteLine("Enter account type Current or Saving");
                            string _AccountType = (Console.ReadLine()!);

                            float interest = 0;
                            int overdraftLimit = 0;

                            if (_AccountType == "Saving")
                            {
                                Console.WriteLine("Enter interest rate:");
                                interest = float.Parse(Console.ReadLine()!);
                            }
                            else if (_AccountType == "Current")
                            {
                                Console.WriteLine("Enter Overdraft Limit:");
                                overdraftLimit = int.Parse(Console.ReadLine()!);
                            }

                            Console.WriteLine("Enter Account no");
                            int _AccountNumber = int.Parse(Console.ReadLine()!);

                            Console.WriteLine("Enter Account Holder name");
                            string _AccountHolderName = (Console.ReadLine()!);

                            Console.WriteLine("Enter initial balance");
                            int _Balance = int.Parse(Console.ReadLine()!);

                            accountServices.CreateAccount(_AccountType, _AccountNumber, 
                                       _AccountHolderName, _Balance, interest, overdraftLimit);
                             

                            break;

                        case "2":   // Ask account no + amount from user
                                    //  update balanc-> record transaction
                            Console.WriteLine("Enter Deposited Account number");
                            int DepositAccountNo = int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Enter Amount to be deposited");
                            int DepositAmount = int.Parse(Console.ReadLine()!);
                            accountServices.DepositService(DepositAccountNo, DepositAmount);
                            break;

                        case "3": // (check rules for withdraw + throw exception) ->update balanc-> record transaction 
                            Console.WriteLine("Enter Withdrwal Account number");
                            int WithDrawAccountNo = int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Enter Withdrawal Amount ");
                            int WithDrawAmount = int.Parse(Console.ReadLine()!);
                            accountServices.WithdrawService(WithDrawAccountNo, WithDrawAmount);
                            break;

                        case "4":
                            Console.WriteLine("Enter source Bank Account no");
                            int SourceAccountNo = int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Enter target  Bank Account no");
                            int TargetAccountNo = int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Enter Amount to be transferred");
                            int TransferAmount = int.Parse(Console.ReadLine()!);
                            accountServices.TransferService(SourceAccountNo, TargetAccountNo, TransferAmount);
                            break;

                        case "5":
                            Console.WriteLine("Viewing Account Details");
                            Console.WriteLine("Enter account no to view ");
                            int AccountNoDetail = int.Parse(Console.ReadLine()!);
                            accountServices.ViewAccountService(AccountNoDetail);
                            break;

                        case "6":
                            Console.WriteLine("Enter account no to see transaction details");
                            int AccNo=int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Showing Transaction History");
                            accountServices.ViewTransactionService(AccNo);
                            break;

                        case "7": return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }

                }
                catch (InsufficientBalanceException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (InvalidAccountException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (InvalidAmountException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (TransferToSameAccountException ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }

        }
    }


}