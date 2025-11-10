using Microsoft.EntityFrameworkCore;
using TaskManagement.Core;
using TaskManagement.Core.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq; 

namespace TaskManagement.Infrastructure
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync(bool? isCompleted, string? sortBy)
        {
         
            var query = _context.Tasks.AsQueryable();

            if (isCompleted.HasValue)
            {
                query = query.Where(t => t.IsCompleted == isCompleted.Value);
            }

           
            if (!string.IsNullOrEmpty(sortBy) && sortBy.ToLower() == "duedate")
            {
                query = query.OrderBy(t => t.DueDate); 
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt); 
            }

          
            return await query.ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }


        public async Task UpdateAsync(TaskItem task)
        {
       
            await _context.SaveChangesAsync();
        }
    }
}