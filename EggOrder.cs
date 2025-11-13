using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyRes
{
    class EggOrder
    {
        private static  int _instanceCount = 0;
        private int _quantity;
        public int? _quality=null;
        public EggOrder(int quantity)
        {
            
            _quantity = quantity;
        }
        public int getQuantity()
        {
            return _quantity;
        }
        public int? getQuality()
        {
            _instanceCount++;
            if (_instanceCount % 2 == 0)
            {
                return null;
            }
            else
            {
                Random rand = new Random();
                int res = rand.Next(1, 101);
                _quality = res;
                return res;
            }
        }
        public void Crack(){
            if (_quality < 25)
            {
                throw new Exception("Quantity too low to crack.");

            }
        }
        public void discardShell() {}
        public void Cook() {}

    }
}
