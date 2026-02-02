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

	private void Anadir_Clicked(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(txtTarea.Text))
		{
			Tareas.Add(new Tarea { Texto = txtTarea.Text });
			txtTarea.Text = string.Empty;
		}
	}

	private void Borrar_Clicked(object sender, EventArgs e)
	{
		if (sender is Button boton && boton.BindingContext is Tarea tarea)
		{
			Tareas.Remove(tarea);
		}
	}

	private void EliminarSeleccionados_Clicked(object sender, EventArgs e)
	{
		var seleccionados = Tareas.Where(t => t.IsChecked).ToList();
		foreach (var t in seleccionados)
			Tareas.Remove(t);

		btnEliminarSeleccionados.IsVisible = false;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		Dispatcher.StartTimer(TimeSpan.FromMilliseconds(300), () =>
		{
			btnEliminarSeleccionados.IsVisible = Tareas.Any(t => t.IsChecked);
			return true;
		});
	}
}
