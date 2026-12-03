using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Staff;

internal sealed class BridgeStaffOverviewDto
{
    [JsonPropertyName(StaffConstants.Total)]
    public int? Total { get; set; }

    [JsonPropertyName(StaffConstants.VacanciesSummary)]
    public string? VacanciesSummary { get; set; }

    [JsonPropertyName(StaffConstants.CoachingCount)]
    public int? CoachingCount { get; set; }

    [JsonPropertyName(StaffConstants.CoachingMax)]
    public int? CoachingMax { get; set; }

    [JsonPropertyName(StaffConstants.MedicalCount)]
    public int? MedicalCount { get; set; }

    [JsonPropertyName(StaffConstants.MedicalMax)]
    public int? MedicalMax { get; set; }

    [JsonPropertyName(StaffConstants.RecruitmentCount)]
    public int? RecruitmentCount { get; set; }

    [JsonPropertyName(StaffConstants.RecruitmentMax)]
    public int? RecruitmentMax { get; set; }

    [JsonPropertyName(StaffConstants.CoachingVacancies)]
    public BridgeStaffVacanciesDto? CoachingVacancies { get; set; }

    [JsonPropertyName(StaffConstants.MedicalVacancies)]
    public BridgeStaffVacanciesDto? MedicalVacancies { get; set; }

    [JsonPropertyName(StaffConstants.RecruitmentVacancies)]
    public BridgeStaffVacanciesDto? RecruitmentVacancies { get; set; }
}

internal sealed class BridgeStaffVacanciesDto
{
    [JsonPropertyName("StaffVacancies")]
    public List<BridgeStaffVacancyDto>? Vacancies { get; set; }
}

internal sealed class BridgeStaffVacancyDto
{
    [JsonPropertyName("Count")]
    public int? Count { get; set; }

    [JsonPropertyName("DisplayString")]
    public string? Role { get; set; }
}
