using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Transaction doing SBI Bank");
            IBank sbi = BankFactory.getBankObject("SBI");
            sbi.ValidateCard();
            sbi.BankTransfer();
            sbi.CheckBalanace();
            sbi.MiniStatement();
            sbi.WithdrawMoney();
            Console.WriteLine("Transaction doing AXIX Bank");
            IBank axix = BankFactory.getBankObject("AXIX");
            axix.ValidateCard();
            axix.BankTransfer();
            axix.CheckBalanace();
            axix.MiniStatement();
            axix.WithdrawMoney();
            Console.ReadKey();
        }
    }
    public interface IBank
    {
        void ValidateCard();
        void WithdrawMoney();
        void CheckBalanace();
        void BankTransfer();
        void MiniStatement();
    }

    public class BankFactory
    {
        public static IBank getBankObject(string BankType)
        {
            IBank BankObject = null;
            if(BankType == "SBI")
            {
                BankObject = new SBI();
            }
            else if(BankType == "AXIX")
            {
                BankObject = new AXIX();
            }
            return BankObject;
        }
    }

    public class SBI : IBank
    {
        public void ValidateCard()
        {
            Console.WriteLine("SBI Bank Validate Card");
        }
        public void WithdrawMoney()
        {
            Console.WriteLine("SBI Bank Withdraw Money");
        }
        public void CheckBalanace()
        {
            Console.WriteLine("SBI Bank Check Balanace");
        }
        public void BankTransfer()
        {

            Console.WriteLine("SBI Bank Bank Transfer");
        }
        public void MiniStatement()
        {
            Console.WriteLine("SBI Bank Mini Statement");
        }
        }
    public class AXIX : IBank
    {
        public void BankTransfer()
        {
            Console.WriteLine("AXIX Bank Bank Transfer");
        }
        public void CheckBalanace()
        {
            Console.WriteLine("AXIX Bank Check Balanace");
        }
        public void MiniStatement()
        {
            Console.WriteLine("AXIX Bank Mini Statement");
        }
        public void ValidateCard()
        {
            Console.WriteLine("AXIX Bank Validate Card");
        }
        public void WithdrawMoney()
        {
            Console.WriteLine("AXIX Bank Withdraw Money");
        }
    }
}
