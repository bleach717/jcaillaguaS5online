using jcaillaguaS5online.Models;

namespace jcaillaguaS5online.Views;

public partial class vPersona : ContentPage
{
    private Persona personaSeleccionada;
    public vPersona()
	{
		InitializeComponent();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        App.perosnRepository.AddNewPerson(txtNombre.Text);
        lblMensaje.Text = App.perosnRepository.mensaje;
    }

    private void btnListar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        List<Persona> person = App.perosnRepository.GetAllPeople();
        listarPersonas.ItemsSource = person;
        lblMensaje.Text= App.perosnRepository.mensaje;
    }

    private void listarPersonas_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        personaSeleccionada = e.CurrentSelection.FirstOrDefault() as Persona;

        if (personaSeleccionada != null)
        {
            txtNombre.Text = personaSeleccionada.Name;
            btnActualizar.IsEnabled = true;
            btnEliminar.IsEnabled = true;
        }
        else
        {
            btnActualizar.IsEnabled = false;
            btnEliminar.IsEnabled = false;
        }
    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        if (personaSeleccionada == null) return;

        App.perosnRepository.ActualizarPerson(personaSeleccionada.Id, txtNombre.Text);
        await DisplayAlert("Info", "Actualizado", "OK");
        btnListar_Clicked(sender, e);
    }

    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        if (personaSeleccionada == null) return;

        bool confirmar = await DisplayAlert("Confirmar", $"¿Deseas eliminar a {personaSeleccionada.Name}?", "Sí", "No");
        if (confirmar)
        {
            App.perosnRepository.EliminarPerson(personaSeleccionada.Id);
            await DisplayAlert("Info", "Eliminado", "OK");
            txtNombre.Text = "";
            btnListar_Clicked(sender, e);
        }
    }
}