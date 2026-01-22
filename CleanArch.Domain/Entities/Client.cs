using CleanArch.Domain.Validation;
using System.Net.Mail;

namespace CleanArch.Domain.Entities
{
    public sealed class Client : Entity
    {
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public bool IsActive { get; private set; }

        public Client(string name, string email, string phone)
        {
            ValidateDomain(name, email, phone);
        }
        public Client() { }

        private void ValidateDomain(string name, string email, string phone)
        {
            DomainValidation.When(string.IsNullOrEmpty(name), "Invalid name. Name is required");
            DomainValidation.When(!ValidateEmail(email), "Invalid email format.");
            DomainValidation.When(!ValidatePhone(phone), "Invalid phone format.");
            Name = name;
            Email = email;
            Phone = phone;
            IsActive = true;
        }

        private bool ValidateEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool ValidatePhone(string phone)
        {
            phone = phone.Trim();

            // Permitir + no início para código de país
            if (phone.StartsWith("+"))
                phone = phone.Substring(1);

            // Validar se todos os caracteres restantes são dígitos
            if (!long.TryParse(phone, out _))
                return false;

            return phone.Length >= 8 && phone.Length <= 15;
        }

        public void Deactivate()
        {
            if (!IsActive)
            {
                return;
            }
            IsActive = false;
        }

        public void Activate()
        {
            if (IsActive)
            {
                return;
            }
            IsActive = true;
        }
    }
}
