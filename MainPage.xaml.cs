using System.Linq;
using CetTodoApp.Data;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();

        //FakeDb.AddToDo("Test1", DateTime.Now.AddDays(-1));
        //FakeDb.AddToDo("Test2", DateTime.Now.AddDays(1));
        //FakeDb.AddToDo("Test3", DateTime.Now);

        _ = InitPageAsync();
    }

    private async Task InitPageAsync()
    {
        var allItems = await TodoDatabase.GetItemsAsync(); 
        
        if (!allItems.Any()) 
        {
            await TodoDatabase.CreateAsync("Test2", DateTime.Now.AddDays(1));
            await TodoDatabase.CreateAsync("Test3", DateTime.Now);
        }
        
        await RefreshListViewAsync();
    }

    private async Task  RefreshListViewAsync()
    {
        //TasksListView.ItemsSource = null;
        
        var items = await TodoDatabase.GetRecentlyCompletedOrNotCompletedAsync();

        TasksListView.ItemsSource = items;
    }

    private async void AddButton_OnClicked(object? sender, EventArgs e)
    {
        var titleText = Title.Text?.Trim();
        var dueDate   = DueDate.Date;
        
        if (string.IsNullOrWhiteSpace(titleText))
        {
            await DisplayAlert("Validation", "PLEASE ENTER A TITLE.", "OK");
            return;
        }

        if (dueDate < DateTime.Today)
        {
            await DisplayAlert("Validation", "DUE DATE CANNOT BE IN THE PAST!", "OK");
            return;
        }

        try //sorunu try-catch çözdü
        {
            //FakeDb.AddToDo(titleText.Trim(), DueDate.Date);
            await TodoDatabase.CreateAsync(titleText, dueDate);

            Title.Text = string.Empty;
            DueDate.Date = DateTime.Today;

            await RefreshListViewAsync();
        }
        catch(Exception ex) 
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void RefreshListView()
    {
        TasksListView.ItemsSource = null;
        TasksListView.ItemsSource = FakeDb.Data
            .Where(x => !x.IsComplete ||
                        (x.IsComplete && x.DueDate > DateTime.Now.AddDays(-1)))
            .ToList();
    }
    
    private async void TasksListView_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is TodoItem item)
        {
            //FakeDb.ChageCompletionStatus(item);
            item.IsComplete = !item.IsComplete;
            await TodoDatabase.SaveItemAsync(item);
            await RefreshListViewAsync();
        }
        if (sender is ListView listView)
            listView.SelectedItem = null;
    }

    private async void OnItemCheckChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is TodoItem item)
        {
            bool wasOverdueAndIncomplete = item.IsOverdue;
            
            item.IsComplete = e.Value;
            await TodoDatabase.SaveItemAsync(item);
            
            if (wasOverdueAndIncomplete && e.Value)
            {
                await RefreshListViewAsync();
            }
        }
    }
    
    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is MenuItem menuItem && menuItem.CommandParameter is TodoItem item)
        {
            bool confirm = await DisplayAlert(
                "Delete",
                $"Delete '{item.Title}'?",
                "Yes",
                "No");

            if (!confirm)
                return;

            await TodoDatabase.DeleteAsync(item);
            await RefreshListViewAsync();   
        }
    }

}

