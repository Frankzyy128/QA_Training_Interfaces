
namespace InterfaceProject
{
    public class AssassinatedPresident : IComparable<AssassinatedPresident>
    {
        public DateTime Assassinated { get; }

        public AssassinatedPresident(string name, string address, DateTime dob, DateTime assassinated) : base(name, address, dob)
        {
            Assassinated = assassinated;
        }

        public int CompareTo(AssassinatedPresident? other)
        {
            throw new NotImplementedException();
        }
    }
}
