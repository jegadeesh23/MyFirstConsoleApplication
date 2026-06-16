using System;

namespace Principle
{
    interface transactionMode
    {
        void SendPayment();

        void ReceivePayment();

        // public void CashWithDrawMethod();
    }

    public class Solid
    {
        public Solid()
        {
            // Console.WriteLine ("Start small. Ship something.");
            Console.WriteLine("From Payment Class");
            var bankpayment = new BankPayment();
            bankpayment.SendPayment();
            bankpayment.ReceivePayment();
            bankpayment.CashWithDrawMethod();

            Console.WriteLine("");

            Console.WriteLine("From UPI Payment class");
            var upi = new UPIPayment();
            upi.SendPayment();
            upi.ReceivePayment();
            // upi.CashWithDrawMethod();
        }
    }

    public class User
    {
        public void RegisterUser()
        {
            Console.WriteLine("Register User");
        }
    }

    public class Transaction : transactionMode
    {
        public virtual void SendPayment()
        {
            Console.WriteLine("SendPayment Method");
        }

        public virtual void ReceivePayment()
        {
            Console.WriteLine("ReceivePayment Method");
        }

    }

    public class BankPayment : Transaction
    {
        public override void SendPayment()
        {
            Console.WriteLine("SendPayment Method");
        }

        public override void ReceivePayment()
        {
            Console.WriteLine("ReceivePayment Method");
        }

        public void CashWithDrawMethod()
        {
            Console.WriteLine("Cash With Draw Method");
        }
    }

    public class UPIPayment : Transaction
    {
        public override void SendPayment()
        {
            Console.WriteLine("SendPayment Method from UPIPayment");
            //   base.SendPayment();
        }
    }

}