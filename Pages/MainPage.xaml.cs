using System;
using Tarea6Maui.PageModels;

namespace Tarea6Maui.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Asignamos el ViewModel al BindingContext
            BindingContext = new RegisterViewModel();
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            var vm = BindingContext as RegisterViewModel;
            if (vm == null)
                return;

            string errorMessage;
            bool isValid = vm.Validate(out errorMessage);

            if (!isValid)
            {
                await DisplayAlert("Error en el formulario", errorMessage, "Aceptar");
                return;
            }

            await DisplayAlert(
                "Registro completo",
                "El formulario se envió correctamente.\n¡Usuario registrado!",
                "Aceptar");

            vm.Clear();
        }
    }
}
