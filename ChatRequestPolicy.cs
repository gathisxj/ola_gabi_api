using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ola_gabi_api;

internal static class ChatRequestPolicy
{
    public static IReadOnlyList<string> Examples { get; } =
        Array.AsReadOnly(new[] { "Sinto ansiedade", "Estou triste", "Sinto solidão" });

    private const string Work = "Estou tendo um momento difícil no trabalho.";
    private const string PublicFacingWork = "No trabalho, o que mais pesa para mim é lidar com o público.";
    private const string PublicInteraction = "Tenho dificuldade em lidar com o público.";
    private const string Mistreatment = "Sinto que algumas pessoas me tratam mal.";
    private const string Stress = "Sinto que estou lidando com muita pressão.";
    private const string General = "Estou passando por um momento difícil e gostaria de apoio.";

    public static bool IsGeminiPrompt(string message) =>
        Examples.Contains(message, StringComparer.Ordinal) || message is Work or PublicFacingWork or PublicInteraction or Mistreatment or Stress or General;

    public const string Crisis = "Sinto muito que isso esteja tão difícil. Se você corre risco de se machucar agora ou já se machucou, ligue para o SAMU pelo botão em Ajuda imediata. Se puder, chame alguém de confiança para ficar com você. O CVV também está disponível para apoio emocional.";

    private static string Normalize(string message)
    {
        var normalized = string.Concat(message.ToLowerInvariant().Normalize(NormalizationForm.FormD)
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark));
        return " " + Regex.Replace(normalized, @"[^\p{L}\p{N}]+", " ").Trim() + " ";
    }

    public static bool MentionsCrisis(string message) =>
        Matches(Normalize(message), "suicidio", "suicidar", "me matar", "me mato", "tirar minha vida",
            "acabar com minha vida", "quero morrer", "vou morrer", "nao quero viver", "nao quero mais viver",
            "me machucar", "me machuquei", "automutilacao", "me cortar", "me cortei", "tomar todos os remedios",
            "quero sumir", "morrer", "suicida", "acabar com tudo", "dar fim a minha vida");

    private static bool Matches(string text, params string[] phrases) =>
        phrases.Any(phrase => text.Contains($" {phrase} ", StringComparison.Ordinal));
}
