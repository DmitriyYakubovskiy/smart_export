using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using smart_export.DataAccess.Contexts;
using smart_export.Entities;

namespace smart_export.Services;

public class ApplicationSeeder
{
    private const int DefaultDemoAnamnesesTargetCount = 500;

    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApplicationSeeder> _logger;

    public ApplicationSeeder(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        ILogger<ApplicationSeeder> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync();
        await SeedUsersAsync();
        await SeedDemoAnamnesesAsync(cancellationToken);
    }

    private async Task SeedRolesAsync()
    {
        string[] roles = ["Admin", "Director", "User"];

        foreach (var role in roles)
        {
            if (await _roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(role));

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(x => x.Description));
                throw new InvalidOperationException($"Failed to create role '{role}': {errors}");
            }
        }
    }

    private async Task SeedUsersAsync()
    {
        SeedUser[] seedUsers =
        [
            new SeedUser(
                _configuration["Admin:Email"] ?? "admin@smart-export.local",
                _configuration["Admin:Password"] ?? "admin123",
                "Admin"),
            new SeedUser(
                _configuration["Seed:Director:Email"] ?? "director@smart-export.local",
                _configuration["Seed:Director:Password"] ?? "director123",
                "Director"),
            new SeedUser(
                _configuration["Seed:User:Email"] ?? "user@smart-export.local",
                _configuration["Seed:User:Password"] ?? "user123",
                "User"),
        ];

        foreach (var seedUser in seedUsers)
        {
            var user = await _userManager.FindByEmailAsync(seedUser.Email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = seedUser.Email,
                    Email = seedUser.Email,
                    EmailConfirmed = true,
                };

                var createResult = await _userManager.CreateAsync(user, seedUser.Password);

                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(x => x.Description));
                    throw new InvalidOperationException($"Failed to create user '{seedUser.Email}': {errors}");
                }
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains(seedUser.Role, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            if (roles.Count > 0)
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, roles);

                if (!removeResult.Succeeded)
                {
                    var errors = string.Join("; ", removeResult.Errors.Select(x => x.Description));
                    throw new InvalidOperationException($"Failed to update roles for '{seedUser.Email}': {errors}");
                }
            }

            var addResult = await _userManager.AddToRoleAsync(user, seedUser.Role);

            if (!addResult.Succeeded)
            {
                var errors = string.Join("; ", addResult.Errors.Select(x => x.Description));
                throw new InvalidOperationException($"Failed to assign role '{seedUser.Role}' to '{seedUser.Email}': {errors}");
            }
        }
    }

    private async Task SeedDemoAnamnesesAsync(CancellationToken cancellationToken)
    {
        var demoDataEnabled = _configuration.GetValue<bool>("Seed:DemoDataEnabled");

        if (!demoDataEnabled)
        {
            return;
        }

        var targetCount = Math.Max(
            0,
            _configuration.GetValue<int?>("Seed:DemoAnamnesesTargetCount") ?? DefaultDemoAnamnesesTargetCount);

        var existingCount = await _context.StructuredAnamneses.CountAsync(cancellationToken);

        if (existingCount >= targetCount)
        {
            _logger.LogInformation(
                "Skipping demo anamnesis seed because the database already contains {ExistingCount} rows.",
                existingCount);
            return;
        }

        var adminEmail = _configuration["Admin:Email"] ?? "admin@smart-export.local";
        var admin = await _userManager.FindByEmailAsync(adminEmail);
        var adminId = admin?.Id;

        var itemsToAdd = targetCount - existingCount;
        var items = BuildDemoAnamneses(adminId, existingCount, itemsToAdd);

        await _context.StructuredAnamneses.AddRangeAsync(items, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Seeded {AddedCount} demo anamneses. Total rows should now be close to {TargetCount}.",
            items.Count,
            targetCount);
    }

    private static List<StructuredAnamnesis> BuildDemoAnamneses(string? adminUserId, int startIndex, int count)
    {
        var items = new List<StructuredAnamnesis>(count);

        for (var i = 0; i < count; i++)
        {
            var globalIndex = startIndex + i;
            var patientNumber = (globalIndex / 4) + 1;
            var visitNumber = (globalIndex % 4) + 1;

            items.Add(BuildDemoAnamnesis(patientNumber, visitNumber, globalIndex, adminUserId));
        }

        return items;
    }

    private static StructuredAnamnesis BuildDemoAnamnesis(
        int patientNumber,
        int visitNumber,
        int globalIndex,
        string? adminUserId)
    {
        var scenario = patientNumber % 5;
        var patientCode = $"P-{patientNumber:000}";
        var baseDate = new DateTime(2025, 01, 05).AddDays((patientNumber * 11) % 320);
        var anamnesisDate = baseDate.AddMonths((visitNumber - 1) * 2).AddDays((patientNumber + visitNumber) % 9);
        var hasCag = scenario is 0 or 1 or 3;
        var hasIntervention = scenario is 0 or 3;
        var isInvalid = globalIndex % 19 == 0;
        var isApprovedInvalid = globalIndex % 37 == 0;

        var anamnesis = scenario switch
        {
            0 => BuildCoronaryDiseaseRecord(patientCode, patientNumber, visitNumber, anamnesisDate, hasCag, hasIntervention),
            1 => BuildStemiRecord(patientCode, patientNumber, visitNumber, anamnesisDate, hasCag, hasIntervention),
            2 => BuildHypertensionRecord(patientCode, patientNumber, visitNumber, anamnesisDate),
            3 => BuildDiabetesCadRecord(patientCode, patientNumber, visitNumber, anamnesisDate, hasCag, hasIntervention),
            _ => BuildArrhythmiaRecord(patientCode, patientNumber, visitNumber, anamnesisDate, hasCag),
        };

        if (isInvalid)
        {
            anamnesis.Temperature = 48.2m;
            anamnesis.FreeComment = AppendComment(anamnesis.FreeComment, "Contains intentionally invalid temperature for review flow.");
        }

        if (isApprovedInvalid)
        {
            anamnesis.Bmi = 120m;
            anamnesis.InvalidColumnsJson = AnamnesisValidationService.SerializeInvalidColumns([nameof(StructuredAnamnesis.Bmi)]);
            anamnesis.ReviewApprovedAtUtc = anamnesisDate.Date.AddDays(1).AddHours(9).ToUniversalTime();
            anamnesis.ReviewApprovedByUserId = adminUserId;
            anamnesis.FreeComment = AppendComment(anamnesis.FreeComment, "BMI outlier is intentionally pre-approved.");
        }

        return anamnesis;
    }

    private static StructuredAnamnesis BuildCoronaryDiseaseRecord(
        string patientCode,
        int patientNumber,
        int visitNumber,
        DateTime anamnesisDate,
        bool hasCag,
        bool hasIntervention)
    {
        return new StructuredAnamnesis
        {
            PatientCode = patientCode,
            AnamnesisDate = anamnesisDate,
            Disease = "Coronary artery disease",
            StElevationType = "No ST elevation",
            QWaveType = visitNumber >= 3 ? "No Q" : "Transient Q",
            MyocardialInfarctionType = visitNumber == 1 ? "NSTEMI" : "Post ACS follow-up",
            Localization = PickFrom(["Anterior wall", "Lateral wall", "Posterior wall"], patientNumber + visitNumber),
            SeverityClass = PickFrom(["I", "II", "III"], patientNumber + visitNumber),
            CagPerformed = hasCag,
            CagResult = hasCag ? PickFrom(["LAD 70% stenosis", "LCx 60% stenosis", "RCA 50% stenosis"], patientNumber) : null,
            CagResultDetailed = hasCag ? "Stable coronary lesions without acute occlusion" : null,
            CagDate = hasCag ? anamnesisDate.AddDays(-Math.Min(visitNumber, 3)) : null,
            Tbca = hasIntervention ? "Yes" : "No",
            InterventionDate = hasIntervention ? anamnesisDate.AddDays(-Math.Min(visitNumber, 2)) : null,
            Stenting = hasIntervention ? "Yes" : "No",
            StentType = hasIntervention ? PickFrom(["DES", "BMS"], patientNumber + visitNumber) : null,
            InstrumentalStudies = """[{"study":"ecg","result":"ischemic changes"}]""",
            HypertensionDuration = $"{5 + (patientNumber % 12)} years",
            MaxBp = $"{145 + (patientNumber % 25)}/{90 + (visitNumber % 10)}",
            ComfortableBp = $"{120 + (patientNumber % 10)}/{75 + (visitNumber % 8)}",
            TargetBp = "130/80",
            TargetBpValue = "<130/80",
            PastDiseases = """["hypertension"]""",
            Operations = hasIntervention ? """["coronary stenting"]""" : """[]""",
            DiabetesStatus = PickFrom(["No", "Prediabetes"], patientNumber),
            CovidVaccination = PickFrom(["Yes", "No"], patientNumber + 1),
            RhythmDisorders = PickFrom(["None", "Rare extrasystoles"], visitNumber),
            ExerciseTolerance = PickFrom(["Preserved", "Reduced", "Moderately reduced"], patientNumber + visitNumber),
            StrokeHistory = "No",
            AnginaDynamics = PickFrom(["Stable", "Improving", "No angina"], patientNumber + visitNumber),
            FluorographyResult = "No acute findings",
            ChestStudies = """[{"study":"xray","result":"no acute changes"}]""",
            FamilyHistory = """["father had coronary disease"]""",
            SmokingStatus = PickFrom(["Never", "Former smoker"], patientNumber),
            Complaints = PickComplaintJson(["chest discomfort", "shortness of breath on exertion"], visitNumber),
            HeightCm = 168 + (patientNumber % 16),
            WeightKg = 72 + (patientNumber % 22) - visitNumber,
            Bmi = 24.1m + (patientNumber % 7) + (visitNumber * 0.2m),
            Temperature = 36.5m + ((patientNumber + visitNumber) % 3) * 0.1m,
            Spo2 = 97 + (patientNumber % 3),
            TotalCholesterol = 4.6m + (patientNumber % 5) * 0.3m,
            Ldl = 2.5m + (patientNumber % 6) * 0.2m,
            Hdl = 1.0m + (visitNumber % 3) * 0.1m,
            Triglycerides = 1.2m + (patientNumber % 5) * 0.2m,
            Creatinine = 82 + (patientNumber % 24),
            UricAcid = 290 + (patientNumber % 90),
            Hba1c = 5.3m + (patientNumber % 3) * 0.2m,
            Glucose = 4.9m + (patientNumber % 4) * 0.2m,
            FreeComment = $"CAD follow-up visit {visitNumber} for patient {patientCode}.",
        };
    }

    private static StructuredAnamnesis BuildStemiRecord(
        string patientCode,
        int patientNumber,
        int visitNumber,
        DateTime anamnesisDate,
        bool hasCag,
        bool hasIntervention)
    {
        return new StructuredAnamnesis
        {
            PatientCode = patientCode,
            AnamnesisDate = anamnesisDate,
            Disease = "Myocardial infarction",
            StElevationType = "ST elevation",
            QWaveType = "Q positive",
            MyocardialInfarctionType = "STEMI",
            Localization = PickFrom(["Inferior wall", "Anterior wall", "Septal wall"], patientNumber),
            SeverityClass = PickFrom(["II", "III", "IV"], visitNumber + patientNumber),
            CagPerformed = hasCag,
            CagResult = hasCag ? PickFrom(["RCA occlusion", "LAD subtotal stenosis", "Multivessel disease"], patientNumber + visitNumber) : null,
            CagResultDetailed = hasCag ? "Acute coronary syndrome treated per protocol" : null,
            CagDate = hasCag ? anamnesisDate.AddDays(-1) : null,
            Tbca = hasIntervention ? "Yes" : "No",
            InterventionDate = hasIntervention ? anamnesisDate.AddDays(-1) : null,
            Stenting = hasIntervention ? "Yes" : "No",
            StentType = hasIntervention ? PickFrom(["DES", "BMS"], patientNumber) : null,
            InstrumentalStudies = """[{"study":"echo","result":"regional wall motion abnormality"}]""",
            HypertensionDuration = $"{7 + (patientNumber % 15)} years",
            MaxBp = $"{150 + (patientNumber % 35)}/{95 + (visitNumber % 12)}",
            ComfortableBp = $"{125 + (patientNumber % 12)}/{78 + (visitNumber % 6)}",
            TargetBp = "130/80",
            TargetBpValue = "<130/80",
            PastDiseases = """["hypertension","dyslipidemia"]""",
            Operations = hasIntervention ? """["primary PCI"]""" : """[]""",
            DiabetesStatus = PickFrom(["No", "Type 2 diabetes"], patientNumber + visitNumber),
            CovidVaccination = PickFrom(["Yes", "No"], patientNumber),
            RhythmDisorders = PickFrom(["None", "Atrial fibrillation", "Ventricular extrasystoles"], visitNumber),
            ExerciseTolerance = PickFrom(["Markedly reduced", "Reduced"], patientNumber),
            StrokeHistory = PickFrom(["No", "No", "Yes"], patientNumber + 2),
            StrokeDate = patientNumber % 11 == 0 ? anamnesisDate.AddYears(-2) : null,
            AnginaDynamics = PickFrom(["Persistent symptoms", "Improving", "Rare angina"], visitNumber + patientNumber),
            FluorographyResult = "No acute findings",
            ChestStudies = """[{"study":"ct","result":"post infarction changes"}]""",
            FamilyHistory = """["premature coronary disease in family"]""",
            SmokingStatus = PickFrom(["Current smoker", "Former smoker"], patientNumber),
            Complaints = PickComplaintJson(["chest pain", "weakness", "dyspnea"], visitNumber),
            HeightCm = 165 + (patientNumber % 18),
            WeightKg = 78 + (patientNumber % 26) - visitNumber,
            Bmi = 25.7m + (patientNumber % 8) + (visitNumber * 0.3m),
            Temperature = 36.6m + (visitNumber % 2) * 0.1m,
            Spo2 = 95 + (patientNumber % 4),
            TotalCholesterol = 5.1m + (patientNumber % 6) * 0.35m,
            Ldl = 3.0m + (patientNumber % 5) * 0.25m,
            Hdl = 0.9m + (visitNumber % 3) * 0.1m,
            Triglycerides = 1.5m + (patientNumber % 6) * 0.25m,
            Creatinine = 88 + (patientNumber % 35),
            UricAcid = 320 + (patientNumber % 110),
            Hba1c = 5.5m + (patientNumber % 6) * 0.3m,
            Glucose = 5.1m + (patientNumber % 7) * 0.45m,
            FreeComment = $"STEMI follow-up visit {visitNumber} for patient {patientCode}.",
        };
    }

    private static StructuredAnamnesis BuildHypertensionRecord(
        string patientCode,
        int patientNumber,
        int visitNumber,
        DateTime anamnesisDate)
    {
        return new StructuredAnamnesis
        {
            PatientCode = patientCode,
            AnamnesisDate = anamnesisDate,
            Disease = "Hypertension",
            StElevationType = "No ST elevation",
            QWaveType = "No Q",
            MyocardialInfarctionType = "None",
            Localization = "None",
            SeverityClass = PickFrom(["I", "II", "III"], patientNumber + visitNumber),
            CagPerformed = false,
            HypertensionDuration = $"{3 + (patientNumber % 20)} years",
            MaxBp = $"{160 + (patientNumber % 35)}/{100 + (visitNumber % 15)}",
            ComfortableBp = $"{125 + (patientNumber % 10)}/{80 + (visitNumber % 7)}",
            TargetBp = "130/80",
            TargetBpValue = "<130/80",
            PastDiseases = """["hypertension"]""",
            Operations = """[]""",
            DiabetesStatus = PickFrom(["No", "Prediabetes"], patientNumber),
            CovidVaccination = PickFrom(["Yes", "No"], patientNumber + visitNumber),
            RhythmDisorders = PickFrom(["None", "Rare extrasystoles"], patientNumber),
            ExerciseTolerance = PickFrom(["Preserved", "Moderately reduced"], visitNumber),
            StrokeHistory = PickFrom(["No", "Yes", "No"], patientNumber),
            StrokeDate = patientNumber % 14 == 0 ? anamnesisDate.AddYears(-1).AddMonths(-3) : null,
            AnginaDynamics = "No angina",
            FluorographyResult = "No acute findings",
            ChestStudies = """[{"study":"xray","result":"normal"}]""",
            FamilyHistory = """["hypertension in family"]""",
            SmokingStatus = PickFrom(["Never", "Former smoker"], patientNumber + 1),
            Complaints = PickComplaintJson(["headache", "blood pressure fluctuations"], visitNumber),
            HeightCm = 167 + (patientNumber % 17),
            WeightKg = 68 + (patientNumber % 25) + visitNumber,
            Bmi = 22.8m + (patientNumber % 10) * 0.6m,
            Temperature = 36.4m + (visitNumber % 3) * 0.1m,
            Spo2 = 97 + (patientNumber % 3),
            TotalCholesterol = 4.2m + (patientNumber % 7) * 0.25m,
            Ldl = 2.2m + (patientNumber % 6) * 0.2m,
            Hdl = 1.1m + (visitNumber % 2) * 0.1m,
            Triglycerides = 1.0m + (patientNumber % 5) * 0.18m,
            Creatinine = 76 + (patientNumber % 22),
            UricAcid = 280 + (patientNumber % 100),
            Hba1c = 5.1m + (patientNumber % 4) * 0.2m,
            Glucose = 4.8m + (patientNumber % 5) * 0.25m,
            FreeComment = $"Hypertension monitoring visit {visitNumber} for patient {patientCode}.",
        };
    }

    private static StructuredAnamnesis BuildDiabetesCadRecord(
        string patientCode,
        int patientNumber,
        int visitNumber,
        DateTime anamnesisDate,
        bool hasCag,
        bool hasIntervention)
    {
        return new StructuredAnamnesis
        {
            PatientCode = patientCode,
            AnamnesisDate = anamnesisDate,
            Disease = "Coronary artery disease with type 2 diabetes",
            StElevationType = "No ST elevation",
            QWaveType = visitNumber % 2 == 0 ? "No Q" : "Q positive",
            MyocardialInfarctionType = visitNumber == 1 ? "NSTEMI" : "Chronic coronary syndrome",
            Localization = PickFrom(["Anterior wall", "Inferior wall"], patientNumber),
            SeverityClass = PickFrom(["II", "III"], patientNumber + visitNumber),
            CagPerformed = hasCag,
            CagResult = hasCag ? PickFrom(["Diffuse multivessel disease", "LAD and RCA stenosis"], patientNumber + visitNumber) : null,
            CagResultDetailed = hasCag ? "High risk diabetic coronary disease pattern" : null,
            CagDate = hasCag ? anamnesisDate.AddDays(-2) : null,
            Tbca = hasIntervention ? "Yes" : "No",
            InterventionDate = hasIntervention ? anamnesisDate.AddDays(-2) : null,
            Stenting = hasIntervention ? "Yes" : "No",
            StentType = hasIntervention ? "DES" : null,
            InstrumentalStudies = """[{"study":"echo","result":"mild hypokinesia"}]""",
            HypertensionDuration = $"{8 + (patientNumber % 14)} years",
            MaxBp = $"{150 + (patientNumber % 30)}/{92 + (visitNumber % 10)}",
            ComfortableBp = $"{122 + (patientNumber % 11)}/{76 + (visitNumber % 7)}",
            TargetBp = "130/80",
            TargetBpValue = "<130/80",
            PastDiseases = """["type 2 diabetes","hypertension"]""",
            Operations = hasIntervention ? """["planned PCI"]""" : """[]""",
            DiabetesStatus = "Type 2 diabetes",
            CovidVaccination = PickFrom(["Yes", "No"], patientNumber),
            RhythmDisorders = PickFrom(["None", "Atrial fibrillation"], visitNumber),
            ExerciseTolerance = PickFrom(["Reduced", "Markedly reduced"], patientNumber),
            StrokeHistory = PickFrom(["No", "Yes", "No"], patientNumber + visitNumber),
            StrokeDate = patientNumber % 17 == 0 ? anamnesisDate.AddYears(-3) : null,
            AnginaDynamics = PickFrom(["Stable", "Improving", "Worsening"], patientNumber + visitNumber),
            FluorographyResult = "No acute findings",
            ChestStudies = """[{"study":"xray","result":"no infiltrates"}]""",
            FamilyHistory = """["diabetes and coronary disease in family"]""",
            SmokingStatus = PickFrom(["Current smoker", "Former smoker", "Never"], patientNumber),
            Complaints = PickComplaintJson(["fatigue", "dyspnea", "exercise intolerance"], visitNumber),
            HeightCm = 162 + (patientNumber % 20),
            WeightKg = 82 + (patientNumber % 24) + visitNumber,
            Bmi = 29.4m + (patientNumber % 9) * 0.5m,
            Temperature = 36.5m + (visitNumber % 2) * 0.1m,
            Spo2 = 96 + (patientNumber % 3),
            TotalCholesterol = 5.0m + (patientNumber % 6) * 0.32m,
            Ldl = 2.8m + (patientNumber % 6) * 0.24m,
            Hdl = 0.95m + (visitNumber % 3) * 0.08m,
            Triglycerides = 1.8m + (patientNumber % 7) * 0.25m,
            Creatinine = 90 + (patientNumber % 40),
            UricAcid = 310 + (patientNumber % 120),
            Hba1c = 6.2m + (patientNumber % 7) * 0.25m,
            Glucose = 6.0m + (patientNumber % 8) * 0.35m,
            FreeComment = $"Diabetic CAD follow-up visit {visitNumber} for patient {patientCode}.",
        };
    }

    private static StructuredAnamnesis BuildArrhythmiaRecord(
        string patientCode,
        int patientNumber,
        int visitNumber,
        DateTime anamnesisDate,
        bool hasCag)
    {
        return new StructuredAnamnesis
        {
            PatientCode = patientCode,
            AnamnesisDate = anamnesisDate,
            Disease = "Coronary artery disease with arrhythmia",
            StElevationType = "No ST elevation",
            QWaveType = "No Q",
            MyocardialInfarctionType = "None",
            Localization = PickFrom(["Lateral wall", "Posterior wall"], patientNumber),
            SeverityClass = PickFrom(["II", "III"], visitNumber),
            CagPerformed = hasCag,
            CagResult = hasCag ? PickFrom(["Non critical stenosis", "Moderate LAD lesion"], patientNumber + visitNumber) : null,
            CagResultDetailed = hasCag ? "Arrhythmia predominant clinical course" : null,
            CagDate = hasCag ? anamnesisDate.AddDays(-4) : null,
            Tbca = "No",
            Stenting = "No",
            InstrumentalStudies = """[{"study":"holter","result":"paroxysmal atrial fibrillation"}]""",
            HypertensionDuration = $"{4 + (patientNumber % 18)} years",
            MaxBp = $"{140 + (patientNumber % 28)}/{88 + (visitNumber % 10)}",
            ComfortableBp = $"{118 + (patientNumber % 12)}/{74 + (visitNumber % 8)}",
            TargetBp = "130/80",
            TargetBpValue = "<130/80",
            PastDiseases = """["hypertension","arrhythmia"]""",
            Operations = """[]""",
            DiabetesStatus = PickFrom(["No", "Prediabetes"], patientNumber),
            CovidVaccination = PickFrom(["Yes", "No"], patientNumber + visitNumber + 1),
            RhythmDisorders = PickFrom(["Atrial fibrillation", "Frequent extrasystoles"], patientNumber),
            ExerciseTolerance = PickFrom(["Reduced", "Moderately reduced"], visitNumber + patientNumber),
            StrokeHistory = PickFrom(["No", "Yes", "No"], patientNumber + 3),
            StrokeDate = patientNumber % 13 == 0 ? anamnesisDate.AddYears(-4) : null,
            AnginaDynamics = PickFrom(["Rare episodes", "Stable"], patientNumber),
            FluorographyResult = "No acute findings",
            ChestStudies = """[{"study":"xray","result":"normal"}]""",
            FamilyHistory = """["atrial fibrillation in relatives"]""",
            SmokingStatus = PickFrom(["Never", "Former smoker", "Current smoker"], patientNumber + visitNumber),
            Complaints = PickComplaintJson(["palpitations", "fatigue"], visitNumber),
            HeightCm = 164 + (patientNumber % 19),
            WeightKg = 70 + (patientNumber % 23) + (visitNumber / 2m),
            Bmi = 23.9m + (patientNumber % 8) * 0.55m,
            Temperature = 36.4m + (visitNumber % 3) * 0.1m,
            Spo2 = 96 + (patientNumber % 4),
            TotalCholesterol = 4.5m + (patientNumber % 5) * 0.27m,
            Ldl = 2.4m + (patientNumber % 5) * 0.18m,
            Hdl = 1.0m + (visitNumber % 2) * 0.09m,
            Triglycerides = 1.3m + (patientNumber % 6) * 0.2m,
            Creatinine = 80 + (patientNumber % 28),
            UricAcid = 295 + (patientNumber % 105),
            Hba1c = 5.2m + (patientNumber % 4) * 0.2m,
            Glucose = 4.9m + (patientNumber % 5) * 0.25m,
            FreeComment = $"Arrhythmia-focused visit {visitNumber} for patient {patientCode}.",
        };
    }

    private static string PickFrom(string[] values, int index)
    {
        return values[Math.Abs(index) % values.Length];
    }

    private static string PickComplaintJson(string[] complaints, int visitNumber)
    {
        var selected = complaints
            .Take(Math.Clamp(visitNumber, 1, complaints.Length))
            .Select(x => $"\"{x}\"");

        return $"[{string.Join(",", selected)}]";
    }

    private static string AppendComment(string? current, string suffix)
    {
        if (string.IsNullOrWhiteSpace(current))
        {
            return suffix;
        }

        return $"{current} {suffix}";
    }

    private sealed record SeedUser(string Email, string Password, string Role);
}
