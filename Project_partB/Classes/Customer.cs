    namespace Project_partB.Classes
{
    public class Customer : BaseClass
    {
        public override string Identifier
        {
            get => CustomerId;
            set => CustomerId = value;
        }
        public string CustomerId
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }
        public string FullName
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }
        public decimal BonusBalance
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

        public void AddBonuses(decimal amount)
        {
            throw new NotImplementedException();
        }
        public void SpendBonuses(decimal amount)
        {
            throw new NotImplementedException();
        }
        public override string GetDescription()
        {
            throw new NotImplementedException();
        }
    }
}
