using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Popups;

namespace MyRes
{   
    class Employee
    {
        private static  int _InstanseQuantity = 0;
        public object _CurrentFood = null;
        private bool _hasPrepared = false;
        public Employee() { }   
        public object NewRequest(int Quantity, object Food)
        {
            _InstanseQuantity++;
            _hasPrepared=false;
            bool swap = _InstanseQuantity % 3 == 0;
                _CurrentFood = swap
                    ? (Food is ChickenOrder ? new EggOrder(Quantity) : new ChickenOrder(Quantity))
                    : (Food is ChickenOrder ? new ChickenOrder(Quantity) : new EggOrder(Quantity));

                return _CurrentFood;

        }
        public object CopyRequest()
        {
            if (_CurrentFood == null)
                throw new Exception("Нет предыдущего заказа для копирования");
            if (_CurrentFood is ChickenOrder chicken)
                return new ChickenOrder(chicken.getQuantity());

            if (_CurrentFood is EggOrder egg)
                return _CurrentFood;
            _hasPrepared =false;

            return null;
        }


        public string? Inspect(object obj)
        {
            if (obj is ChickenOrder chicken)
                return $"Заказ: Курица, Кол-во: {chicken.getQuantity()}";
            else if (obj is EggOrder egg)
            {
                if (egg._quality == null)
                {
                    return egg.getQuality().ToString();
                }
                return egg._quality.ToString();
            }
            return null;
        }

        public string PrepareFood(object obj)
        {
            if (_hasPrepared)
                throw new Exception("Еда уже приготовлена");
            bool eggQuality = true;

            if (obj is ChickenOrder chicken)
            {
                for (int i = 0; i < chicken.getQuantity(); i++)
                {
                    chicken.CutUp();
                }

                chicken.Cook();
                _hasPrepared=true;
                return "Приготовленное блюдо: Курица";
            }
            else if (obj is EggOrder egg)
            {
                try
                {
                    for (int i = 0; i < egg.getQuantity(); i++)
                    {
                        try
                        {
                            egg.Crack();
                        }
                        catch
                        {
                            eggQuality = false;
                        }

                        egg.discardShell();
                    }

                    egg.Cook();
                    _hasPrepared=true;
                }
                catch (Exception ex)
                {
                    return ex.ToString();
                }
                return "Приготовленное блюдо: Яйцо. ";
            }

            return "Неизвестный тип заказа";
        }


    }
}
