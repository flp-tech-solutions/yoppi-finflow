using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace FinFlow.Helpers;

/// <summary>
/// Mensagens de validacao em portugues para todo atributo que nao definiu a propria mensagem
/// (sem isto aparecem as padroes do .NET em ingles, como "The X field is required.").
/// </summary>
public class MensagensEmPortugues : IValidationMetadataProvider
{
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        // Numeros e datas nao anulaveis ganham um "obrigatorio" implicito do .NET, com texto em ingles: declara o nosso.
        var tipo = context.Key.ModelType;
        if (context.Key.MetadataKind == ModelMetadataKind.Property
            && tipo.IsValueType && Nullable.GetUnderlyingType(tipo) is null
            && !context.ValidationMetadata.ValidatorMetadata.OfType<RequiredAttribute>().Any())
            context.ValidationMetadata.ValidatorMetadata.Add(new RequiredAttribute { ErrorMessage = "Preencha o campo {0}." });

        foreach (var attr in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
        {
            if (!string.IsNullOrEmpty(attr.ErrorMessage) || attr.ErrorMessageResourceType is not null) continue;
            attr.ErrorMessage = attr switch
            {
                RequiredAttribute => "Preencha o campo {0}.",
                RangeAttribute => "O campo {0} deve estar entre {1} e {2}.",
                StringLengthAttribute s when s.MinimumLength > 0 => "O campo {0} deve ter entre {2} e {1} caracteres.",
                StringLengthAttribute => "O campo {0} pode ter no máximo {1} caracteres.",
                MaxLengthAttribute => "O campo {0} pode ter no máximo {1} caracteres.",
                MinLengthAttribute => "O campo {0} deve ter pelo menos {1} caracteres.",
                EmailAddressAttribute => "Informe um e-mail válido em {0}.",
                CompareAttribute => "Os campos {0} e {1} não conferem.",
                _ => attr.ErrorMessage,
            };
        }
    }

    /// <summary>Mensagens do model binding (valor invalido, numero esperado, campo obrigatorio).</summary>
    public static void Aplicar(MvcOptions o)
    {
        o.ModelMetadataDetailsProviders.Add(new MensagensEmPortugues());
        var m = o.ModelBindingMessageProvider;
        m.SetValueMustNotBeNullAccessor(campo => $"Preencha o campo {campo}.");
        m.SetMissingBindRequiredValueAccessor(campo => $"Preencha o campo {campo}.");
        m.SetMissingKeyOrValueAccessor(() => "Informe um valor.");
        m.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
        m.SetUnknownValueIsInvalidAccessor(campo => $"Valor inválido em {campo}.");
        m.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
        m.SetValueMustBeANumberAccessor(campo => $"O campo {campo} precisa ser um número.");
        m.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
        m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Valor inválido.");
        m.SetNonPropertyValueMustBeANumberAccessor(() => "Informe um número.");
        m.SetMissingRequestBodyRequiredValueAccessor(() => "O corpo da requisição está vazio.");
    }
}
