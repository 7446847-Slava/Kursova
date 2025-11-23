using System;

namespace HRManagement.BLL
{
    public class DepartmentNotFoundException : Exception
    {
        public DepartmentNotFoundException() { }
        public DepartmentNotFoundException(string message) : base(message) { }
        public DepartmentNotFoundException(string message, Exception inner) : base(message, inner) { }
    }
}