namespace HRManagement.BLL
{
    public class Position
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public decimal BaseSalary { get; set; }
        public int MonthlyWorkingHours { get; set; }

        public override string ToString()
        {
            return $"[ID: {Id}] {Name} (ЗП: {BaseSalary:C}, Годин: {MonthlyWorkingHours})";
        }
    }
}