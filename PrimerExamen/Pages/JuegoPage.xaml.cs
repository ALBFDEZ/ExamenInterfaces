namespace PrimerExamen.Pages;

public partial class JuegoPage : ContentPage
{
	readonly Random rnd = new();

	public JuegoPage()
	{
		InitializeComponent();
	}

	private async void Numero_Clicked(object sender, EventArgs e)
	{
		if (sender is Button boton && int.TryParse(boton.Text, out int numeroUsuario))
		{
			int numeroAleatorio = rnd.Next(1, 4);

			if (numeroUsuario == numeroAleatorio)
			{
				boton.BackgroundColor = Colors.Green;
				await DisplayAlertAsync("Resultado", "Ganador", "OK");
			}
			else
			{
				boton.BackgroundColor = Colors.Red;
				await DisplayAlertAsync("Resultado", "Perdedor", "OK");
			}

			await Task.Delay(800);
			boton.BackgroundColor = Colors.LightGray;
		}
	}
}
