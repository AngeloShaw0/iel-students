using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;


namespace IELStudents.Validation
{
    public class CPFAttribute : ValidationAttribute
    {
        public CPFAttribute()
        {
            ErrorMessage = "CPF inválido.";
        }


        public override bool IsValid(object value)
        {
            var cpf = value as string;
            if (string.IsNullOrEmpty(cpf)) return false;


            // Remover máscara
            var digits = Regex.Replace(cpf, "[^0-9]", "");
            if (digits.Length != 11) return false;


            // Verifica se todos os dígitos são iguais
            if (new string(digits[0], 11) == digits) return false;


            // Validação dos dígitos verificadores
            int[] numbers = digits.Select(c => int.Parse(c.ToString())).ToArray();


            int sum = 0;
            for (int i = 0; i < 9; i++) sum += numbers[i] * (10 - i);
            int result = sum % 11;
            int firstDigit = (result < 2) ? 0 : 11 - result;
            if (numbers[9] != firstDigit) return false;


            sum = 0;
            for (int i = 0; i < 10; i++) sum += numbers[i] * (11 - i);
            result = sum % 11;
            int secondDigit = (result < 2) ? 0 : 11 - result;
            if (numbers[10] != secondDigit) return false;


            return true;
        }
    }
}