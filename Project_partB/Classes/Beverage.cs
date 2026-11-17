using Project_partB.Interfaces;

namespace Project_partB.Classes
{
    public class Beverage : BaseClass, IRecipePreparable, ICloneable, IComparable<Beverage>
    {
        public override string Identifier
        {
            get => Name;
            set => Name = value;
        }
        public string Name
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }
        public decimal Price
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }
        public int VolumeMl
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }
        public Dictionary<string, int> Recipe;

        public void Prepare()
        {
            throw new NotImplementedException();
        }
        public int GetPreparationTimeSec()
        {
            throw new NotImplementedException();
        }
        public object Clone()
        {
            throw new NotImplementedException();
        }

        public int CompareTo(Beverage other)
        {
            throw new NotImplementedException();
        }

        public override string GetDescription()
        {
            throw new NotImplementedException();
        }
    }
}
