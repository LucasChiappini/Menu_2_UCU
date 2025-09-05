using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{

    /// <summary>
    /// Representa un conjunto de platillos pedidos tanto por una mesa como para
    /// llevar.
    /// </summary>
    public class Order // segun lo que pide la letra, a mi parecer Order seria la clase experta. Debido a que tiene la lista de Dishes.
    {
        private List<Dish> dishes = new List<Dish>();

        
        
        
        public void AddToOrder(Dish dish)
        {
            dishes.Add(dish);
        }
        
        public void Clear()
        {
            dishes.Clear();
        }
        
        public double GetTotal() // en este caso, se aplica el getTotal en order. La clase orden es la que tiene la infromacion necesaria como para poder calcular el total.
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