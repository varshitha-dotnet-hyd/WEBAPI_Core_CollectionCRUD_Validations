using WEBAPI_Core_CollectionCRUD_Validations.Models;

namespace WEBAPI_Core_CollectionCRUD_Validations.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private static List<Employee> _employees = new List<Employee>()
        {
            new Employee{ Id=1, Name="Varshitha", Department="Development", MobileNumber="9876543210", Email="varshitha@gmail.com"},
            new Employee{ Id=2, Name="Akshit", Department="HR", MobileNumber="9812345670", Email="akshit@gmail.com"},
            new Employee{ Id=3, Name="Kavya", Department="IT", MobileNumber="1234567890", Email="kavya@gmail.com"},
            new Employee{ Id=4, Name="Harshith", Department="Development", MobileNumber="567891230", Email="harsh@gmail.com"},
        };
        public Employee GetEmployeeById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        public List<Employee> GetAllEmployees()
        {
            return _employees;
        }

        public List<Employee> GetEmployeesByDept(string department)
        {
            List<Employee> deptEmployees = new List<Employee>();
            foreach (Employee employee in _employees)
            {
                if (employee.Department == department)
                    deptEmployees.Add(employee);
            }
            return deptEmployees;
        }

        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
        }

        public void UpdateEmployee(Employee employee)
        {
            Employee existing = GetEmployeeById(employee.Id);
            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Department = employee.Department;
                existing.MobileNumber = employee.MobileNumber;
                existing.Email = employee.Email;
            }
        }

        public void DeleteEmployee(int id)
        {
            Employee employee = GetEmployeeById(id);
            if (employee != null)
            {
                _employees.Remove(employee);
            }
        }
        public void UpdateEmployeeEmail(int id, string email)
        {
            Employee employee = GetEmployeeById(id);
            if (employee != null)
            {
                employee.Email = email;
            }
        }
    }
}
