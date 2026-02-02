using System.Collections.ObjectModel;
using PrimerExamen.Models;

namespace PrimerExamen.Pages;

public partial class ChecklistPage : ContentPage
{
	public ObservableCollection<Tarea> Tareas { get; set; } = new();

	public ChecklistPage()
	{
		InitializeComponent();
		ListaTareas.ItemsSource = Tareas;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		// Cargar tareas desde almacenamiento local
		var data = await LocalStorage.LoadAsync<List<Tarea>>();
		if (data != null)
		{
			Tareas.Clear();
			foreach (var t in data)
				Tareas.Add(t);
		}

		// Mostrar botón eliminar si hay tareas marcadas
		Dispatcher.StartTimer(TimeSpan.FromMilliseconds(300), () =>
		{
			btnEliminarSeleccionados.IsVisible = Tareas.Any(t => t.IsChecked);
			return true;
		});
	}

	private async void GuardarCambios()
	{
		await LocalStorage.SaveAsync(Tareas.ToList());
	}

	private void Anadir_Clicked(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(txtTarea.Text))
		{
			Tareas.Add(new Tarea
			{
				Texto = txtTarea.Text,
				IsChecked = false
			});

			txtTarea.Text = string.Empty;
			GuardarCambios();
		}
	}

	private void Borrar_Clicked(object sender, EventArgs e)
	{
		if (sender is Button boton && boton.BindingContext is Tarea tarea)
		{
			Tareas.Remove(tarea);
			GuardarCambios();
		}
	}

	private void EliminarSeleccionados_Clicked(object sender, EventArgs e)
	{
		var seleccionados = Tareas.Where(t => t.IsChecked).ToList();

		foreach (var t in seleccionados)
			Tareas.Remove(t);

		GuardarCambios();
		btnEliminarSeleccionados.IsVisible = false;
	}

	// ⭐ IMPORTANTE: Guardar cuando se marca o desmarca una casilla
	private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
	{
		GuardarCambios();
	}
}
