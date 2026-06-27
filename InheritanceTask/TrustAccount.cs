using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace InheritanceTask;

internal class TrustAccount : Account 
{
    public TrustAccount(string name = "Unnamed Account", double balance = 0.0, double fee = 0.0 ) : base(name, balance)
    {
        this.fee = fee;
        this.date = DateTime.Now.Date.ToString();
        this.transactions = new List<string>();
    }
    public double fee { get; private set; }     
    public string date { get; private set; }
    public List<string> transactions { get;  set; }
    public int count { get; private set; } = 0;
    public override bool Withdraw(double amount)
    {
        int year = DateTime.Now.Year;
        if (balance - amount >= 0)
        {
            balance -= amount;
            count ++;
            if (this.GetType().Name == "TrustAccount")
            {
                if (count > 3)
                {
                    return false;
                }
                if (DateTime.Today.AddYears(1) > DateTime.Now)
                {
                    return true;
                }
                return true;
            }
            } else
        {
            return false;
        }
        return false;
    }
}
