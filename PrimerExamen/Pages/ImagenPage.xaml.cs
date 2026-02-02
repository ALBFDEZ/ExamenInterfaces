using Microsoft.Maui.Storage;

namespace PrimerExamen.Pages;

public partial class ImagenPage : ContentPage
{
	private string _lastImagePath;

	public ImagenPage()
	{
		InitializeComponent();
	}

	private async void Toolbar_Hola_Clicked(object sender, EventArgs e)
	{
		await DisplayAlertAsync("Mensaje", "Hola", "OK");
	}

	private async void CargarImagen_Clicked(object sender, EventArgs e)
	{
		var result = await FilePicker.Default.PickAsync(new PickOptions
		{
			PickerTitle = "Selecciona una imagen",
			FileTypes = FilePickerFileType.Images
		});

		if (result != null)
		{
			var stream = await result.OpenReadAsync();
			img.Source = ImageSource.FromStream(() => stream);

			// Guardamos la ruta real del archivo para abrirlo luego
			_lastImagePath = result.FullPath;
		}
	}

	private async void Imagen_DobleClic(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(_lastImagePath))
			return;

		// Abrir la imagen con el visor nativo del sistema
		await Launcher.OpenAsync(new OpenFileRequest
		{
			File = new ReadOnlyFile(_lastImagePath)
		});
	}
}
