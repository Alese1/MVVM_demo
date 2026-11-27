using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MVVM_demo.Models
{
    internal class Calculator
    {
        public decimal NDS = 0.2m;

        public decimal CalculateDiscount(decimal price, decimal discount)
        {
            var clampedDisount = Math.Clamp(discount, 5, 99);
            return price * clampedDisount / 100;
        }

        public decimal FinalPrice(decimal price, decimal discount, bool isNDS)
        {
            var finalPrice = price - CalculateDiscount(price, discount);
            return isNDS ? finalPrice * (1 + NDS) : finalPrice;
        }
    }
}
