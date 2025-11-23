using HRManagement.BLL;

namespace HRManagement.Tests
{
    [TestClass]
    public class EmployeeServiceTests
    {
        [TestMethod]
        public void AddEmployee_ShouldIncreaseEmployeeCount()
        {
            var service = new EmployeeService();
            int initialCount = service.GetAllEmployees().Count;
            var employee = new Employee { FirstName = "Test", LastName = "User" };

            service.AddEmployee(employee);

            Assert.AreEqual(initialCount + 1, service.GetAllEmployees().Count);

        }

        [TestMethod]
        public void GetEmployeeById_WithInvalidId_ShouldThrowException()
        {
            var service = new EmployeeService();
            int invalidId = -999;

            Assert.ThrowsException<EmployeeNotFoundException>(() => 
            {
                service.GetEmployeeById(invalidId);
            });
        }

        [TestMethod]
        public void GetSortedEmployees_BySalary_ShouldSortCorrectly()
        {

            var service = new EmployeeService();

            var emp1 = new Employee { FirstName = "High", Salary = 5000 };
            var emp2 = new Employee { FirstName = "Low", Salary = 2000 };
            var emp3 = new Employee { FirstName = "Mid", Salary = 3000 };
            
            service.AddEmployee(emp1);
            service.AddEmployee(emp2);
            service.AddEmployee(emp3);

            var sortedList = service.GetSortedEmployees(EmployeeSortCriteria.BySalary);

            int lowIndex = sortedList.FindIndex(e => e.FirstName == "Low");
            int midIndex = sortedList.FindIndex(e => e.FirstName == "Mid");
            int highIndex = sortedList.FindIndex(e => e.FirstName == "High");

            Assert.IsTrue(lowIndex < midIndex, "Low salary should come before Mid salary");
            Assert.IsTrue(midIndex < highIndex, "Mid salary should come before High salary");
        }
    }
}