using Project_partB.Enums;

namespace Project_partB.Classes
{
    public class CoffeeKiosk : BaseClass
    {
        public override string Identifier
        {
            get => KioskId.ToString();
            set => KioskId = int.Parse(value);
        }
        public int KioskId
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }
        public string Address
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }
        public IngredientStock Stock { get; set; }
        public KioskStatus Status { get; set; }

        public void TurnOn()
        {
            throw new NotImplementedException();
        }

        public void ProcessOrder(Order order)
        {
            throw new NotImplementedException();
        }
        public override string GetDescription()
        {
            throw new NotImplementedException();
        }
    }
}
