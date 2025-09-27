using System;
using System.ComponentModel.DataAnnotations;
using Atv4.Validations;

namespace Atv4.ViewModels
{
    public class VeiculoViewModel
    {
        [Required(ErrorMessage = "A Placa é obrigatória.")]
        [RegularExpression(@"^[A-Z]{3}[0-9]{1}[A-Z]{1}[0-9]{2}$",
            ErrorMessage = "A Placa deve estar no padrão Mercosul (ex: ABC1D23).")]
        [PlacaUnica(ErrorMessage = "Esta placa já está cadastrada.")]
        public string Placa { get; set; }

        [Required(ErrorMessage = "O Renavam é obrigatório.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "O Renavam deve conter 11 dígitos.")]
        [RenavamValido(ErrorMessage = "O Renavam informado é inválido.")]
        public string Renavam { get; set; }

        [Required(ErrorMessage = "O Chassi é obrigatório.")]
        [RegularExpression(@"^[A-HJ-NPR-Z0-9]{17}$",
            ErrorMessage = "O Chassi deve conter 17 caracteres alfanuméricos (sem I, O ou Q).")]
        public string Chassi { get; set; }

        [Required(ErrorMessage = "O Ano de Fabricação é obrigatório.")]
        [Range(1980, 2100, ErrorMessage = "O Ano de Fabricação deve ser entre 1980 e o ano atual.")]
        public int AnoFabricacao { get; set; }

        [Required(ErrorMessage = "O Ano do Modelo é obrigatório.")]
        public int AnoModelo { get; set; }

        [Required(ErrorMessage = "O Tipo de Combustível é obrigatório.")]
        [EnumDataType(typeof(TipoCombustivel))]
        public TipoCombustivel TipoCombustivel { get; set; }

        [RequiredIf("AnoModelo", 2010, ErrorMessage = "O Valor do Seguro é obrigatório para veículos acima de 2010.")]
        [Range(500, double.MaxValue, ErrorMessage = "O Valor do Seguro deve ser no mínimo 500.")]
        public decimal? ValorSeguro { get; set; }

        [Required(ErrorMessage = "O Nome do Proprietário é obrigatório.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "O Nome deve ter entre 6 e 100 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "O Nome deve conter apenas letras e espaços.")]
        public string NomeProprietario { get; set; }
    }

    public enum TipoCombustivel
    {
        Gasolina,
        Diesel,
        Etanol,
        Flex,
        Elétrico,
        GNV
    }
}
