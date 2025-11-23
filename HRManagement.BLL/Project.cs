namespace HRManagement.BLL
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Budget { get; set; }

        public override string ToString()
        {
            return $"[Проект ID: {Id}] {Name} (Бюджет: {Budget:C})";
        }
    }
}