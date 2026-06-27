using System;
using System.Collections.Generic;
using System.Text;

namespace InheritanceTask;

internal class CheckingAccount : Account 
{
    public CheckingAccount(string name = "Unnamed Account", double balance = 0.0, double fee = 0.0) : base(name, balance)
    {
        this.fee = fee;
    }
    public double fee { get; private set; }
}
