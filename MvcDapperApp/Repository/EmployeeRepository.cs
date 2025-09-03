using Dapper;
using MvcDapperApp.Data;
using MvcDapperApp.Models;

namespace MvcDapperApp.Repository
{
    public class EmployeeRepository
    {
        private readonly DapperContext _ctx;
        public EmployeeRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<Employee>> GetAll()
        {
            const string sql = @"
SELECT e.*, d.DepartmentName
FROM Employees e
JOIN Departments d ON e.DepartmentId = d.DepartmentId
ORDER BY e.EmployeeId DESC;";
            using var db = _ctx.CreateConnection();
            return await db.QueryAsync<Employee>(sql);
        }

        public async Task<Employee?> GetById(int id)
        {
            const string sql = @"
SELECT e.*, d.DepartmentName
FROM Employees e
JOIN Departments d ON e.DepartmentId = d.DepartmentId
WHERE e.EmployeeId = @id;";
            using var db = _ctx.CreateConnection();
            return await db.QuerySingleOrDefaultAsync<Employee>(sql, new { id });
        }

        public async Task<int> Add(Employee e)
        {
            const string sql = @"
INSERT INTO Employees
(Name, Email, FatherName, DateOfBirth, Gender, Address, Phone, Nationality,
 DateOfJoin, DepartmentId, Designation, Salary, BankNo)
VALUES
(@Name, @Email, @FatherName, @DateOfBirth, @Gender, @Address, @Phone, @Nationality,
 @DateOfJoin, @DepartmentId, @Designation, @Salary, @BankNo);";
            using var db = _ctx.CreateConnection();
            return await db.ExecuteAsync(sql, e);
        }

        public async Task<int> Update(Employee e)
        {
            const string sql = @"
UPDATE Employees SET
 Name=@Name, Email=@Email, FatherName=@FatherName, DateOfBirth=@DateOfBirth,
 Gender=@Gender, Address=@Address, Phone=@Phone, Nationality=@Nationality,
 DateOfJoin=@DateOfJoin, DepartmentId=@DepartmentId, Designation=@Designation,
 Salary=@Salary, BankNo=@BankNo
WHERE EmployeeId=@EmployeeId;";
            using var db = _ctx.CreateConnection();
            return await db.ExecuteAsync(sql, e);
        }

        public async Task<int> Delete(int id)
        {
            const string sql = "DELETE FROM Employees WHERE EmployeeId=@id;";
            using var db = _ctx.CreateConnection();
            return await db.ExecuteAsync(sql, new { id });
        }
    }
}
