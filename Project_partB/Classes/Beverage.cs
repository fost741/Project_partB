using Project_partB.Interfaces;

namespace Project_partB.Classes
{
    public class Beverage : BaseClass, IRecipePreparable, ICloneable, IComparable<Beverage>
    {
        private string name;
        private decimal price;
        private int volumeMl;
        public override string Identifier
        {
            get => Name;
            set => Name = value;
        }
        public string Name
        {
            get => name;
            set 
            { 
                if(string.IsNullOrEmpty(value) || value.Trim().Length < 3) 
                    throw new ArgumentOutOfRangeException("Name must be at least 3 characters long."); 
                name = value; 
            }
        }
        public decimal Price
        {
            get => price;
            set 
            { 
                if(value < 0m || value > 200m)
                    throw new ArgumentOutOfRangeException("Price must be a positive value not exceeding 200."); 
                price = value; 
            }
        }
        public int VolumeMl
        {
            get => volumeMl;
            set 
            { 
                if(value!=50 && value!=250 && value!=500)
                    throw new ArgumentOutOfRangeException("Volume must be 50, 250, or 500 ml."); 
                volumeMl = value; 
            }
        }
        public Dictionary<string, int> Recipe { get; set; } = new Dictionary<string, int>();

        public void Prepare()
        {
            if(Recipe == null || Recipe.Count == 0)
                throw new InvalidOperationException("Recipe is not defined.");
            foreach (var item in Recipe)
            {
                if (string.IsNullOrEmpty(item.Key)||item.Value <= 0)
                    throw new ArgumentException("Recipe contains invalid ingredient or quantity.");

            }
        }
        public int GetPreparationTimeSec()
        {
           if(Recipe == null || Recipe.Count == 0)
                throw new InvalidOperationException("Recipe is not defined.");
            int totalTime = 10;
            foreach (var item in Recipe)
            {
                totalTime += item.Value * 2;
            }
            return totalTime;
        }
        public object Clone()
        {
            return new Beverage
            {
                Name = this.Name,
                Price = this.Price,
                VolumeMl = this.VolumeMl,
                Recipe = new Dictionary<string, int>(this.Recipe)
            };
        }

        public int CompareTo(Beverage other)
        {
            if (other == null) return 1;
            return this.Price.CompareTo(other.Price);
        }

        public override string GetDescription()
        {
            return $"Beverage: {Name}, Price: {Price:C}, Volume: {VolumeMl}ml, Preparation Time: {GetPreparationTimeSec()} sec";
        }
    }
}
