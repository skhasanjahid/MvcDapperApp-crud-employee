using Dapper;
using MvcDapperApp.Data;
using MvcDapperApp.Models;

namespace MvcDapperApp.Repository
{
    public class DepartmentRepository
    {
        private readonly DapperContext _ctx;
        public DepartmentRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<Department>> GetAll()
        {
            const string sql = "SELECT DepartmentId, DepartmentName FROM Departments ORDER BY DepartmentName";
            using var db = _ctx.CreateConnection();
            return await db.QueryAsync<Department>(sql);
        }

        public async Task<Department?> GetById(int id)
        {
            const string sql = "SELECT DepartmentId, DepartmentName FROM Departments WHERE DepartmentId = @id";
            using var db = _ctx.CreateConnection();
            return await db.QuerySingleOrDefaultAsync<Department>(sql, new { id });
        }

        public async Task<int> Add(Department dept)
        {
            const string sql = "INSERT INTO Departments(DepartmentName) VALUES(@DepartmentName)";
            using var db = _ctx.CreateConnection();
            return await db.ExecuteAsync(sql, dept);
        }

        public async Task<int> Update(Department dept)
        {
            const string sql = "UPDATE Departments SET DepartmentName=@DepartmentName WHERE DepartmentId=@DepartmentId";
            using var db = _ctx.CreateConnection();
            return await db.ExecuteAsync(sql, dept);
        }

        public async Task<int> Delete(int id)
        {
            const string sql = "DELETE FROM Departments WHERE DepartmentId=@id";
            using var db = _ctx.CreateConnection();
            return await db.ExecuteAsync(sql, new { id });
        }
    }
}
