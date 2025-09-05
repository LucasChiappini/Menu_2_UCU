using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    public class OrderHome // para el SRP. haria una clase que solamente se dedique a llevar las ordenes que son para llevar. Es parecido al ejemplo del mensaje de impresora que habiamos visto en unos de los repo de la UCU.
    {
        // y el contenido de esta clase seria parecido al que habiamos hecho en el expert de order.
        
        private List<Dish> dishes = new List<Dish>();

        
        public void AddOrderHome(Dish dish)
        {
            dishes.Add(dish);
        }
        
        public double GetTotal() 
        {
            double total = 0;
            foreach (var dish in dishes)
            {
                total += dish.Price;
            }
            return total;
        }
        
        public bool HasDishes()
        {
            return dishes.Count > 0;
        }
    }
}