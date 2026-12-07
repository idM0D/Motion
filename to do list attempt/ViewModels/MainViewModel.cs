using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using to_do_list_attempt.Models;

namespace to_do_list_attempt.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    public ObservableCollection<ToDoItem> Tasks { get; } = new();

    //command to add item to list
    [RelayCommand]
    private void AddTask() => Tasks.Add(new ToDoItem());

    //command to remove item to list
    [RelayCommand]
    private void RemoveTask(ToDoItem Task) => Tasks.Remove(Task);
}
