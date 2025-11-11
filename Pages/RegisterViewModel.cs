using System;
using System.ComponentModel;

namespace Tarea6Maui.PageModels
{
    public class RegisterViewModel : INotifyPropertyChanged
    {
        // Variables privadas inicializadas (evita errores de null)
        private string name = string.Empty;
        private string email = string.Empty;
        private string password = string.Empty;

        // Propiedades públicas que se conectan con el formulario
        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Email
        {
            get => email;
            set
            {
                if (email != value)
                {
                    email = value;
                    OnPropertyChanged(nameof(Email));
                }
            }
        }

        public string Password
        {
            get => password;
            set
            {
                if (password != value)
                {
                    password = value;
                    OnPropertyChanged(nameof(Password));
                }
            }
        }

        // Método que valida los campos
        public bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                errorMessage = "El nombre no puede estar vacío.";
                return false;
            }

            foreach (char c in Name)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    errorMessage = "El nombre solo puede tener letras y espacios.";
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                errorMessage = "El correo no puede estar vacío.";
                return false;
            }

            if (!Email.Contains("@") || !Email.Contains("."))
            {
                errorMessage = "El correo no tiene un formato válido.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                errorMessage = "La contraseña no puede estar vacía.";
                return false;
            }

            if (Password.Length < 6)
            {
                errorMessage = "La contraseña debe tener al menos 6 caracteres.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        // Limpia los campos después del registro
        public void Clear()
        {
            Name = string.Empty;
            Email = string.Empty;
            Password = string.Empty;
        }

        // Aquí la corrección importante del error CS8612
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
