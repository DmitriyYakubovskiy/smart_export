namespace smart_export.Services;

public static class DatasetFieldCatalog
{
    public static IReadOnlyList<DatasetFieldDefinition> All { get; } =
    [
        new(1, "Id", "ID"),
        new(2, "PatientCode", "Код пациента"),
        new(3, "AnamnesisDate", "Дата анамнеза"),
        new(4, "Disease", "Заболевание"),
        new(5, "StElevationType", "Тип подъема ST"),
        new(6, "QWaveType", "Зубец Q"),
        new(7, "MyocardialInfarctionType", "Тип инфаркта миокарда"),
        new(8, "Localization", "Локализация"),
        new(9, "SeverityClass", "Класс тяжести"),
        new(10, "CagPerformed", "КАГ выполнена"),
        new(11, "CagResult", "Результат КАГ"),
        new(12, "CagResultDetailed", "Результат КАГ детализированный"),
        new(13, "CagDate", "Дата КАГ"),
        new(14, "Tbca", "ТБКА"),
        new(15, "InterventionDate", "Дата ТБКА / стентирования"),
        new(16, "Stenting", "Стентирование"),
        new(17, "StentType", "Тип стента"),
        new(18, "InstrumentalStudies", "Инструментальные исследования с результатом"),
        new(19, "ChestStudies", "Исследования органов грудной клетки"),
        new(20, "FluorographyResult", "Флюорография"),
        new(21, "HypertensionDuration", "Длительность АГ"),
        new(22, "MaxBp", "Максимальное повышение уровня АД"),
        new(23, "ComfortableBp", "Удовлетворительное самочувствие при АД"),
        new(24, "TargetBpValue", "Значение целевого АД"),
        new(25, "TargetBp", "Целевое АД"),
        new(26, "Medications", "Лекарственные препараты"),
        new(27, "PastDiseases", "Перенесенные заболевания"),
        new(28, "DiabetesStatus", "Сахарный диабет"),
        new(29, "CovidVaccination", "Вакцинация от COVID-19"),
        new(30, "StrokeHistory", "ОНМК"),
        new(31, "StrokeDate", "Дата ОНМК"),
        new(32, "Operations", "Операции"),
        new(33, "FamilyHistory", "Наследственный анамнез"),
        new(34, "RhythmDisorders", "Нарушения ритма сердца"),
        new(35, "ExerciseTolerance", "ТФН"),
        new(36, "AnginaDynamics", "Ангинозные боли в динамике"),
        new(37, "Complaints", "Жалобы"),
        new(38, "SmokingStatus", "Курение"),
        new(39, "HeightCm", "Рост, см"),
        new(40, "WeightKg", "Вес, кг"),
        new(41, "Bmi", "ИМТ"),
        new(42, "Temperature", "Температура"),
        new(43, "Spo2", "SpO2"),
        new(44, "TotalCholesterol", "ОХС"),
        new(45, "Ldl", "ЛПНП"),
        new(46, "Hdl", "ЛПВП"),
        new(47, "Triglycerides", "ТГ"),
        new(48, "Creatinine", "Креатинин"),
        new(49, "UricAcid", "Мочевая кислота"),
        new(50, "Hba1c", "Гликированный гемоглобин"),
        new(51, "Glucose", "Глюкоза"),
        new(52, "FreeComment", "Свободный клинический комментарий"),
    ];

    public static string GetFieldTitle(string fieldKey)
    {
        return All.FirstOrDefault(x =>
            string.Equals(x.FieldKey, fieldKey, StringComparison.OrdinalIgnoreCase))?.FieldLabel ?? fieldKey;
    }
}

public record DatasetFieldDefinition(int Id, string FieldKey, string FieldLabel);
