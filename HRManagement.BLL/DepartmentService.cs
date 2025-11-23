using HRManagement.DAL; 
using System;
using System.Collections.Generic;
using System.Linq;

namespace HRManagement.BLL
{
    public class DepartmentService
    {
        private readonly FileStorageService<Department> _storage;
        private readonly List<Department> _departments;
        private const string FILE_PATH = "departments.json";
        private int _nextId;

        public DepartmentService()
        {
            _storage = new FileStorageService<Department>();
            _departments = _storage.Load(FILE_PATH);
            _nextId = (_departments.Count > 0) ? _departments.Max(d => d.Id) + 1 : 1;
        }

        public void SaveChanges()
        {
            _storage.Save(FILE_PATH, _departments);
        }

        public List<Department> GetAllDepartments()
        {
            return new List<Department>(_departments);
        }

        public Department GetDepartmentById(int id)
        {
            var dept = _departments.FirstOrDefault(d => d.Id == id);
            if (dept == null)
            {
                throw new DepartmentNotFoundException($"Department with ID {id} not found.");
            }
            return dept;
        }

        public void AddDepartment(Department department)
        {
            if (department == null) throw new ArgumentNullException(nameof(department));
            department.Id = _nextId++;
            _departments.Add(department);
        }

        public void UpdateDepartment(Department updatedDepartment)
        {
            var existing = GetDepartmentById(updatedDepartment.Id);
            existing.Name = updatedDepartment.Name;
        }

        public List<Department> SearchDepartments(string keyword)
        {
            string lowerKeyword = keyword.ToLower();
            return _departments
                .Where(d => d.Name.ToLower().Contains(lowerKeyword))
                .ToList();
        }
    }
}