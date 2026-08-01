using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace MasterPulse.Application.Surveys;

public static class SurveyResponseSourceHash
{
    private const char Separator = '\u001f';

    public static string Create(RawSurveyResponse response)
    {
        var canonical = string.Join(Separator,
            response.RespondedAt.ToString("O", CultureInfo.InvariantCulture),
            response.NurseName.Trim(),
            response.ProfessionalName.Trim(),
            response.NursingScore.ToString(CultureInfo.InvariantCulture),
            response.MedicalScore.ToString(CultureInfo.InvariantCulture),
            response.Comment?.Trim() ?? string.Empty);

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }
}
