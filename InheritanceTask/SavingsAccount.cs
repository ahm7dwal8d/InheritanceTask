using System;
using System.Collections.Generic;
using System.Text;

namespace InheritanceTask;

internal class SavingsAccount : Account  
{
    public SavingsAccount (string name = "Unnamed Account", double balance = 0.0, double rata = 0.0) : base(name, balance)
    {
        this.rata = rata;
    }

    public double rata { get; private set; }
}
