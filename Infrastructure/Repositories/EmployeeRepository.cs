using System.Diagnostics;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/// <summary>
/// Implementation of IEmployeeRepository using Entity Framework Core
/// </summary>
public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;
    private readonly IMetricsService _metrics;

    public EmployeeRepository(AppDbContext context, IMetricsService metrics)
    {
        _context = context;
        _metrics = metrics;
    }

    public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = await _context.Employees
                .Include(e => e.Phones)
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
            
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("get_by_id", stopwatch.Elapsed.TotalSeconds);
            
            return result;
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("get_by_id", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }

    public async Task<IEnumerable<Employee>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = await _context.Employees
                .Include(e => e.Phones)
                .ToListAsync(cancellationToken);
            
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("get_all", stopwatch.Elapsed.TotalSeconds);
            
            return result;
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("get_all", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }

    public async Task<Employee> AddAsync(Employee entity, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await _context.Employees.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("add", stopwatch.Elapsed.TotalSeconds);
            
            return entity;
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("add", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }

    public async Task UpdateAsync(Employee entity, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            _context.Employees.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
            
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("update", stopwatch.Elapsed.TotalSeconds);
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("update", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var employee = await GetByIdAsync(id, cancellationToken);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync(cancellationToken);
            }
            
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("delete", stopwatch.Elapsed.TotalSeconds);
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("delete", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AnyAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<Employee?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = await _context.Employees
                .Include(e => e.Phones)
                .FirstOrDefaultAsync(e => e.Email == email, cancellationToken);
            
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("get_by_email", stopwatch.Elapsed.TotalSeconds);
            
            return result;
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordDatabaseQuery("get_by_email", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }

    public async Task<IEnumerable<Employee>> GetByDepartmentAsync(string department, CancellationToken cancellationToken = default)
    {
        // Note: Department field doesn't exist in our current Employee entity
        // This method is kept for interface compatibility but returns empty
        // If department is needed, it should be added to the Employee entity
        return await Task.FromResult(Enumerable.Empty<Employee>());
    }

    public async Task<IEnumerable<Employee>> GetActiveEmployeesAsync(CancellationToken cancellationToken = default)
    {
        // Note: IsActive field doesn't exist in our current Employee entity
        // This method is kept for interface compatibility but returns all employees
        // If active status is needed, it should be added to the Employee entity
        return await GetAllAsync(cancellationToken);
    }
}
