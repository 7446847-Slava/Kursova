using HRManagement.DAL; 
using System;
using System.Collections.Generic;
using System.Linq; 

namespace HRManagement.BLL
{
    public class EmployeeService
    {
        private readonly FileStorageService<Employee> _storage;
        private readonly List<Employee> _employees;
        private const string FILE_PATH = "employees.json"; 
        private int _nextId;

        public EmployeeService()
        {
            _storage = new FileStorageService<Employee>();
            _employees = _storage.Load(FILE_PATH);
            _nextId = (_employees.Count > 0) ? _employees.Max(e => e.Id) + 1 : 1;
        }

        public void SaveChanges()
        {
            _storage.Save(FILE_PATH, _employees);
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException(nameof(employee));
            employee.Id = _nextId++;
            _employees.Add(employee);
        }

        public void DeleteEmployee(int id)
        {
            var employee = GetEmployeeById(id);
            _employees.Remove(employee);
        }

        public void UpdateEmployee(Employee updatedEmployee)
        {
            var existingEmployee = GetEmployeeById(updatedEmployee.Id);
            existingEmployee.FirstName = updatedEmployee.FirstName;
            existingEmployee.LastName = updatedEmployee.LastName;
            existingEmployee.AccountNumber = updatedEmployee.AccountNumber;
            existingEmployee.Salary = updatedEmployee.Salary;
            existingEmployee.Department = updatedEmployee.Department;
            existingEmployee.Position = updatedEmployee.Position;
            existingEmployee.WorkExperienceYears = updatedEmployee.WorkExperienceYears;
        }

        public List<Employee> GetAllEmployees()
        {
            return new List<Employee>(_employees);
        }

        public List<Employee> GetSortedEmployees(EmployeeSortCriteria sortBy)
        {
            IQueryable<Employee> query = _employees.AsQueryable();
            switch (sortBy)
            {
                case EmployeeSortCriteria.ByFirstName: 
                    query = query.OrderBy(e => e.FirstName);
                    break;
                case EmployeeSortCriteria.ByLastName: 
                    query = query.OrderBy(e => e.LastName);
                    break;
                case EmployeeSortCriteria.BySalary: 
                    query = query.OrderBy(e => e.Salary);
                    break;
                case EmployeeSortCriteria.None:
                default:
                    break;
            }
            return query.ToList();
        }

        public Employee GetEmployeeById(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                throw new EmployeeNotFoundException($"Employee with ID {id} not found.");
            }
            return employee;
        }

        public List<Employee> GetEmployeesByDepartment(int departmentId)
        {
            return _employees
                .Where(e => e.Department != null && e.Department.Id == departmentId)
                .ToList();
        }

        public List<Employee> GetSortedEmployeesByDepartment(int departmentId, DepartmentEmployeeSortCriteria sortBy)
        {
            IQueryable<Employee> query = _employees
                .Where(e => e.Department != null && e.Department.Id == departmentId)
                .AsQueryable();

            switch (sortBy)
            {
                case DepartmentEmployeeSortCriteria.ByPosition: 
                    query = query.OrderBy(e => e.Position.Name);
                    break;
                case DepartmentEmployeeSortCriteria.ByTotalProjectValue: 
                    query = query.OrderByDescending(e => e.Projects.Sum(p => p.Budget));
                    break;
                case DepartmentEmployeeSortCriteria.None:
                default:
                    break;
            }
            return query.ToList();
        }

        public Employee GetMostProfitableEmployeeByPosition(int positionId)
        {
            return _employees
                .Where(e => e.Position != null && e.Position.Id == positionId)
                .OrderByDescending(e => (e.WorkExperienceYears > 0) ? (e.Projects.Sum(p => p.Budget) / e.WorkExperienceYears) : 0)
                .FirstOrDefault();
        }
        
        public List<Employee> SearchEmployees(string keyword)
        {
            string lowerKeyword = keyword.ToLower();
            return _employees
                .Where(e => e.FirstName.ToLower().Contains(lowerKeyword) ||
                            e.LastName.ToLower().Contains(lowerKeyword))
                .ToList();
        }

        public List<Employee> AdvancedSearchEmployees(string lastName, string accountNumber)
        {
            IQueryable<Employee> query = _employees.AsQueryable();
            if (!string.IsNullOrWhiteSpace(lastName))
            {
                query = query.Where(e => e.LastName.ToLower().Contains(lastName.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(accountNumber))
            {
                query = query.Where(e => e.AccountNumber == accountNumber);
            }
            return query.ToList();
        }
    }
}