using ClassLibrary.DTOs;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

public class IndexBase : ComponentBase
{
    [Inject]
    protected HttpClient Http { get; set; } = default!;

    // UI only knows about DTOs
    protected List<EmployeDTO> Employees = new();  // ✅ Changed from Characters

    protected override async Task OnInitializedAsync()
    {
        await LoadEmployees();  // ✅ Changed from LoadCharacters
    }

    protected async Task LoadEmployees()  // ✅ Changed from LoadCharacters
    {
        Employees = await Http.GetFromJsonAsync<List<EmployeDTO>>("api/employees/Employee") ?? new();  // ✅ Fixed endpoint
    }
}