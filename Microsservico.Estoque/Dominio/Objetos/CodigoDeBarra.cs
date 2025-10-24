namespace Microsservico.Estoque.Dominio.Objetos;

public class CodigoDeBarra
{
    public string Valor { get; private set; }

        // Construtor protegido para EF Core
        //protected CodigoDeBarra() { }

    public CodigoDeBarra(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("O código de barras não pode ser vazio.", nameof(valor));

        valor = valor.Trim();

        if (!valor.All(char.IsDigit))
            throw new ArgumentException("O código de barras deve conter apenas dígitos numéricos.", nameof(valor));

        if (valor.Length != 8 && valor.Length != 13)
            throw new ArgumentException("O código de barras deve ter 8 (EAN-8) ou 13 (EAN-13) dígitos.", nameof(valor));

        if (!EhValido(valor))
            throw new ArgumentException("O código de barras fornecido é inválido.", nameof(valor));

        Valor = valor;
    }

    private static bool EhValido(string codigo)
    {
        if (codigo.Length == 8)
            return ValidarEAN8(codigo);
        if (codigo.Length == 13)
            return ValidarEAN13(codigo);
        return false;
    }

    private static bool ValidarEAN13(string codigo)
    {
        int soma = 0;
        for (int i = 0; i < 12; i++)
        {
            int digito = codigo[i] - '0';
            soma += (i % 2 == 0) ? digito : digito * 3;
        }

        int digitoVerificador = (10 - (soma % 10)) % 10;
        return digitoVerificador == (codigo[12] - '0');
    }

    private static bool ValidarEAN8(string codigo)
    {
        int soma = 0;
        for (int i = 0; i < 7; i++)
        {
            int digito = codigo[i] - '0';
            soma += (i % 2 == 0) ? digito * 3 : digito;
        }

        int digitoVerificador = (10 - (soma % 10)) % 10;
        return digitoVerificador == (codigo[7] - '0');
    }

        // Sobrescreve para comparar corretamente objetos de valor
    public override bool Equals(object? obj)
    {
        if (obj is CodigoDeBarra outro)
            return Valor == outro.Valor;
        return false;
    }

    public override int GetHashCode() => Valor.GetHashCode();

    public override string ToString() => Valor;

        // Conversão implícita opcional para facilitar uso
    public static implicit operator string(CodigoDeBarra codigo) => codigo.Valor;
    public static explicit operator CodigoDeBarra(string valor) => new CodigoDeBarra(valor);
}