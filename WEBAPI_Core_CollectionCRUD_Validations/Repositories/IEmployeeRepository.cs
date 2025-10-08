using Microsoft.AspNetCore.Mvc;
using WEBAPI_Core_CollectionCRUD_Validations.Models;

namespace WEBAPI_Core_CollectionCRUD_Validations.Repositories
{
    public interface IEmployeeRepository
    {
        Employee GetEmployeeById(int id);
        List<Employee> GetAllEmployees();
        List<Employee> GetEmployeesByDept(string department);
        void AddEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
        void DeleteEmployee(int id);
        void UpdateEmployeeEmail(int id, string email);
    }
}
