using SQLite;
namespace CetTodoApp.Data;

public static class TodoDatabase
{
    private static SQLiteAsyncConnection? _db;

    private static async Task Init()
    {
        if (_db != null)
        {
            return;
        }

        var dbPath = Path.Combine(
            (FileSystem.AppDataDirectory),
            "todos.db3");
        
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<TodoItem>();
        
        var count = await _db.Table<TodoItem>().CountAsync();
        if (count == 0)
        {
            var today = DateTime.Today;

            var demoItems = new List<TodoItem> //test itemler gerci gerek yok sanırım ama bilemedim her ihtimale karşı
            {
                new TodoItem
                {
                    Title = "Test1",
                    DueDate = today.AddDays(-1) //gecmis
                },
                new TodoItem
                {
                    Title = "Test2",
                    DueDate = today.AddDays(1) //yarin
                },
                new TodoItem
                {
                    Title = "Test3",
                    DueDate = today //bugun
                }
            };
            await _db.InsertAllAsync(demoItems);
        }
    }

    public static async Task CreateAsync(TodoItem item)
    {
        await Init();
        await _db!.InsertAsync(item);
    }
    
    public static async Task CreateAsync(string title, DateTime dueDate)
    {
        var item = new TodoItem
        {
            Title = title,
            DueDate = dueDate,
        };
        await CreateAsync(item);
    }
    
    public static async Task DeleteAsync(TodoItem item) //delete
    {
        await Init();      
        await _db!.DeleteAsync(item);
    }


    public static async Task<List<TodoItem>> GetItemsAsync()
    {
        await Init();
        return await _db!.Table<TodoItem>()
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }
    
    public static async Task<List<TodoItem>> GetRecentlyCompletedOrNotCompletedAsync()
    {
        await Init();

        var allItems = await _db!
            .Table<TodoItem>()
            .OrderByDescending(t => t.DueDate)
            .ToListAsync();
        
        var visibleItems = allItems
            .Where(t => !t.IsComplete
                        || (t.IsComplete && t.DueDate > DateTime.Now.AddDays(-1)))
            .ToList();
        return visibleItems;
    }
    
    public static async Task ToggleCompletionStatusAsync(TodoItem item)
    {
        await Init();

        item.IsComplete = !item.IsComplete;
        await _db!.UpdateAsync(item);
    }

    public static async Task SaveItemAsync(TodoItem item)
    {
        await Init();

        if (item.Id != 0)
        {
            await _db!.UpdateAsync(item);
        }
        else
        {
            await _db!.InsertAsync(item);
        }
    }
}