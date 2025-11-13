using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MyRes
{
    class ChickenOrder
    {
        private int _quantity;
        public ChickenOrder(int quantity)
        {
            _quantity = quantity;
        }
        public int getQuantity()
        {
            return _quantity;
        }
        public void CutUp()
        {

        }
        public void Cook()
        {

        }
    }
}
