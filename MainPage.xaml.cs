using SQLite;
using System.Collections.ObjectModel;
namespace SistemaMedico;
public partial class MainPage : ContentPage
{
    private readonly SQLiteAsyncConnection _database;
    private readonly ObservableCollection<Paciente> _pacientes = new();
    private readonly Task _inicializacion;
    private bool _guardando;
    public MainPage()
    {
        InitializeComponent();
        ListViewPacientes.ItemsSource = _pacientes;
        var rutaBaseDatos = Path.Combine(FileSystem.AppDataDirectory, "pacientes.db");
        _database = new SQLiteAsyncConnection(rutaBaseDatos);
        _inicializacion = InicializarBaseDatos();
    }
    private async Task InicializarBaseDatos() => await _database.CreateTableAsync<Paciente>();
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await CargarPacientes(); }
        catch (Exception ex) { await DisplayAlertAsync("Error", $"Error al inicializar base de datos: {ex.Message}", "OK"); }
    }
    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (_guardando) return;
        _guardando = true;
        GuardarButton.IsEnabled = false;
        try
        {
            if (string.IsNullOrWhiteSpace(EntryNombre.Text) || string.IsNullOrWhiteSpace(EntryApellido.Text) ||
                string.IsNullOrWhiteSpace(EntryCedula.Text) || PickerMedico.SelectedItem is null)
            {
                await DisplayAlertAsync("Error", "Por favor complete todos los campos obligatorios", "OK");
                return;
            }
            await _inicializacion;
            var cedula = EntryCedula.Text.Trim();
            if (await _database.Table<Paciente>().Where(p => p.Cedula == cedula).CountAsync() > 0)
            {
                await DisplayAlertAsync("Cédula duplicada", "Ya existe un paciente con esa cédula. No se guardó un nuevo registro.", "OK");
                return;
            }
            var nuevoPaciente = new Paciente
            {
                Nombre = EntryNombre.Text.Trim(), Apellido = EntryApellido.Text.Trim(), Cedula = cedula,
                FechaNacimiento = DatePickerNacimiento.Date ?? DateTime.Today,
                Telefono = EntryTelefono.Text?.Trim() ?? "",
                MedicoAsignado = PickerMedico.SelectedItem.ToString() ?? ""
            };
            await _database.InsertAsync(nuevoPaciente);
            _pacientes.Add(nuevoPaciente);
            ActualizarTotal();
            await DisplayAlertAsync("Éxito", "Paciente guardado correctamente", "OK");
            LimpiarFormulario();
        }
        catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint)
        { await DisplayAlertAsync("Cédula duplicada", "Ya existe un paciente con esa cédula.", "OK"); }
        catch (Exception ex) { await DisplayAlertAsync("Error", $"Error al guardar: {ex.Message}", "OK"); }
        finally { _guardando = false; GuardarButton.IsEnabled = true; }
    }
    private void OnLimpiarClicked(object? sender, EventArgs e) => LimpiarFormulario();
    private void LimpiarFormulario()
    {
        EntryNombre.Text = ""; EntryApellido.Text = ""; EntryCedula.Text = ""; EntryTelefono.Text = "";
        DatePickerNacimiento.Date = DateTime.Today;
        PickerMedico.SelectedItem = null;
    }
    private async void OnVerPacientesClicked(object? sender, EventArgs e)
    {
        try
        {
            await CargarPacientes();
            await DisplayAlertAsync("Información", $"Total de pacientes: {_pacientes.Count}", "OK");
        }
        catch (Exception ex) { await DisplayAlertAsync("Error", $"Error al cargar pacientes: {ex.Message}", "OK"); }
    }
    private async Task CargarPacientes()
    {
        await _inicializacion;
        var pacientes = await _database.Table<Paciente>().OrderBy(p => p.Id).ToListAsync();
        _pacientes.Clear();
        foreach (var paciente in pacientes) _pacientes.Add(paciente);
        ActualizarTotal();
    }
    private void ActualizarTotal() => TotalLabel.Text = $"Total de pacientes: {_pacientes.Count}";
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: Paciente paciente }) return;
        if (!await DisplayAlertAsync("Eliminar paciente", $"¿Eliminar a {paciente.Nombre} {paciente.Apellido}?", "Eliminar", "Cancelar")) return;
        try
        {
            await _inicializacion;
            await _database.DeleteAsync(paciente);
            _pacientes.Remove(paciente);
            ActualizarTotal();
            await DisplayAlertAsync("Eliminación", "Paciente eliminado correctamente", "OK");
        }
        catch (Exception ex) { await DisplayAlertAsync("Error", $"Error al eliminar: {ex.Message}", "OK"); }
    }
}
