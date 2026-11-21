using System.Collections.Generic;

namespace Project_partB.Classes
{
    public class IngredientStock
    {
        public Dictionary<string, int> IngredientsMap { get; set; } = new Dictionary<string, int>();

        public bool CheckAndDeduct(Dictionary<string, int> required)
        {
            if(required == null || required.Count == 0)
                throw new ArgumentException("Required ingredients cannot be null or empty.");
            foreach(var item in required)
            {
                if(string.IsNullOrEmpty(item.Key))
                    throw new ArgumentException("Invalid ingredient name Cannot be empty.");
                if (!IngredientsMap.ContainsKey(item.Key) || IngredientsMap[item.Key] < item.Value)
                    return false;
            }
            foreach (var item in required)
            {
                IngredientsMap[item.Key] -= item.Value;
            }
            return true;
        }

        public void RefillStock(string item, int amount)
        {
            if(string.IsNullOrEmpty(item) || item.Trim().Length < 3)
                throw new ArgumentOutOfRangeException("Item name cannot be null or empty and must have at least 3 characters.");
            if(amount < 0 || amount > 100000)
                throw new ArgumentOutOfRangeException("Amount must be a non-negative value not exceeding 100,000.");
            if(IngredientsMap.ContainsKey(item))
            {
                IngredientsMap[item] += amount;
            }
            else
            {
                IngredientsMap[item] = amount;
            }
        }
    }
}
