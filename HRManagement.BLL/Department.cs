namespace HRManagement.BLL
{

    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"[ID: {Id}] {Name}";
        }
    }
}