using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Data;
using TodoListApp.Models;

namespace TodoListApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

       
        public IList<TodoTask>
    TodoTasks { get; set; } = default!;

    
    [BindProperty]
    public TodoTask NewTask { get; set; } = default!;

    
    public async Task OnGetAsync()
    {
    TodoTasks = await _context.Tasks.ToListAsync();
    }

    
    public async Task<IActionResult>
        OnPostSaveAsync()
        {
        if (string.IsNullOrWhiteSpace(NewTask.Title))
        {
        return RedirectToPage();
        }

        if (NewTask.Id == 0)
        {
        
        _context.Tasks.Add(NewTask);
        }
        else
        {
        
        var taskFromDb = await _context.Tasks.FindAsync(NewTask.Id);
        if (taskFromDb != null)
        {
        taskFromDb.Title = NewTask.Title;
        }
        }

        await _context.SaveChangesAsync();
        return RedirectToPage();
        }

        
        public async Task<IActionResult>
            OnPostDeleteAsync(int id)
            {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            }
            return RedirectToPage();
            }

            
            public async Task<IActionResult>
                OnPostToggleAsync(int id)
                {
                var task = await _context.Tasks.FindAsync(id);
                if (task != null)
                {
                task.IsCompleted = !task.IsCompleted;
                await _context.SaveChangesAsync();
                }
                return RedirectToPage();
                }
                }
                }
