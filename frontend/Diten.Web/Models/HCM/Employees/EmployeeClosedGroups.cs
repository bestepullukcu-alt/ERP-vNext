namespace Diten.Web.Models.HCM.Employees;

/// <summary>
/// The cards of fields that do not work yet, each written once: the form draws them as closed boxes and the profile as faded
/// fields. <c>text</c> gives the words of the page that owns them.
/// </summary>
public static class EmployeeClosedGroups
{
    public static ClosedField SystemUser(Func<string, string> text) => new("systemUser", text("SystemUser"), ClosedFieldKind.Choice, "bx-user-circle", 12);

    public static ClosedFieldGroup JobExtra(Func<string, string> text) => new(text("GroupJobExtra"), text("GroupJobExtraText"), "bx-list-ul", new ClosedField[]
    {
        new("offerDate", text("OfferDate"), ClosedFieldKind.Date, "bx-calendar", 4),
        new("noticeDays", text("NoticeDays"), ClosedFieldKind.Text, "bx-time", 4),
        new("grade", text("Grade"), ClosedFieldKind.Choice, "bx-bar-chart", 4),
        new("workplace", text("Workplace"), ClosedFieldKind.Choice, "bx-map", 4),
        new("shift", text("Shift"), ClosedFieldKind.Choice, "bx-time", 4),
        new("cardNumber", text("CardNumber"), ClosedFieldKind.Text, "bx-id-card", 4)
    });

    public static ClosedFieldGroup Address(Func<string, string> text) => new(text("GroupAddress"), text("GroupAddressText"), "bx-map", new ClosedField[]
    {
        new("country", text("Country"), ClosedFieldKind.Choice, "bx-globe"),
        new("city", text("City"), ClosedFieldKind.Text, "bx-map"),
        new("district", text("District"), ClosedFieldKind.Text, "bx-map"),
        new("postalCode", text("PostalCode"), ClosedFieldKind.Text, "bx-hash"),
        new("addressLine", text("AddressLine"), ClosedFieldKind.LongText, "bx-map", 12)
    });

    public static ClosedFieldGroup Emergency(Func<string, string> text) => new(text("GroupEmergency"), text("GroupEmergencyText"), "bx-phone", new ClosedField[]
    {
        new("emergencyName", text("FullName"), ClosedFieldKind.Text, "bx-user", 4),
        new("emergencyRelation", text("Relation"), ClosedFieldKind.Choice, "bx-group", 4),
        new("emergencyPhone", text("Telephone"), ClosedFieldKind.Text, "bx-phone", 4)
    });

    public static ClosedFieldGroup Personal(Func<string, string> text) => new(text("GroupPersonal"), text("GroupPersonalText"), "bx-user", new ClosedField[]
    {
        new("salutation", text("Salutation"), ClosedFieldKind.Choice, "bx-user", 4),
        new("preferredName", text("PreferredName"), ClosedFieldKind.Text, "bx-user", 4),
        new("nationality", text("Nationality"), ClosedFieldKind.Choice, "bx-globe", 4),
        new("gender", text("Gender"), ClosedFieldKind.Choice, "bx-user"),
        new("maritalStatus", text("MaritalStatus"), ClosedFieldKind.Choice, "bx-user")
    });

    public static ClosedFieldGroup Identity(Func<string, string> text) => new(text("GroupIdentity"), text("GroupIdentityText"), "bx-id-card", new ClosedField[]
    {
        new("identityNumber", text("IdentityNumber"), ClosedFieldKind.Text, "bx-id-card", 12),
        new("passportNumber", text("PassportNumber"), ClosedFieldKind.Text, "bx-id-card"),
        new("passportExpiry", text("PassportExpiry"), ClosedFieldKind.Date, "bx-calendar"),
        new("workPermitNumber", text("WorkPermitNumber"), ClosedFieldKind.Text, "bx-id-card"),
        new("workPermitExpiry", text("WorkPermitExpiry"), ClosedFieldKind.Date, "bx-calendar")
    });

    public static ClosedFieldGroup Health(Func<string, string> text) => new(text("GroupHealth"), text("GroupHealthText"), "bx-plus-medical", new ClosedField[]
    {
        new("bloodGroup", text("BloodGroup"), ClosedFieldKind.Choice, "bx-plus-medical"),
        new("healthInsurance", text("HealthInsurance"), ClosedFieldKind.Text, "bx-shield")
    });

    public static ClosedFieldGroup Pay(Func<string, string> text) => new(text("GroupPay"), text("GroupPayText"), "bx-wallet", new ClosedField[]
    {
        new("salary", text("Salary"), ClosedFieldKind.Text, "bx-wallet", 4),
        new("currency", text("Currency"), ClosedFieldKind.Choice, "bx-money", 4),
        new("paymentMethod", text("PaymentMethod"), ClosedFieldKind.Choice, "bx-credit-card", 4),
        new("bankName", text("BankName"), ClosedFieldKind.Text, "bx-building-house", 4),
        new("iban", text("Iban"), ClosedFieldKind.Text, "bx-credit-card", 4),
        new("costCentre", text("CostCentre"), ClosedFieldKind.Text, "bx-hash", 4)
    });

    public static ClosedFieldGroup Dependants(Func<string, string> text) => new(text("GroupDependants"), text("GroupDependantsText"), "bx-group", new ClosedField[]
    {
        new("dependantName", text("FullName"), ClosedFieldKind.Text, "bx-user", 4),
        new("dependantRelation", text("Relation"), ClosedFieldKind.Choice, "bx-group", 4),
        new("dependantBirthDate", text("DateOfBirth"), ClosedFieldKind.Date, "bx-cake", 4)
    }, text("AddPerson"));

    public static ClosedFieldGroup About(Func<string, string> text) => new(text("GroupAbout"), text("GroupAboutText"), "bx-detail", new ClosedField[]
    {
        new("biography", text("Biography"), ClosedFieldKind.LongText, "bx-detail", 12)
    });

    public static ClosedFieldGroup Education(Func<string, string> text) => new(text("GroupEducation"), text("GroupEducationText"), "bx-book", new ClosedField[]
    {
        new("school", text("School"), ClosedFieldKind.Text, "bx-book", 4),
        new("fieldOfStudy", text("FieldOfStudy"), ClosedFieldKind.Text, "bx-book", 4),
        new("graduationYear", text("GraduationYear"), ClosedFieldKind.Text, "bx-calendar", 4)
    }, text("AddSchool"));

    public static ClosedFieldGroup PreviousJobs(Func<string, string> text) => new(text("GroupPreviousJobs"), text("GroupPreviousJobsText"), "bx-briefcase", new ClosedField[]
    {
        new("previousCompany", text("LegalEntity"), ClosedFieldKind.Text, "bx-buildings"),
        new("previousRole", text("GroupRole"), ClosedFieldKind.Text, "bx-briefcase"),
        new("previousFrom", text("StartedOn"), ClosedFieldKind.Date, "bx-calendar"),
        new("previousTo", text("EndedOn"), ClosedFieldKind.Date, "bx-calendar")
    }, text("AddJob"));

    public static ClosedFieldGroup Skills(Func<string, string> text) => new(text("GroupSkills"), text("GroupSkillsText"), "bx-star", new ClosedField[]
    {
        new("skill", text("Skill"), ClosedFieldKind.Choice, "bx-star"),
        new("skillLevel", text("Level"), ClosedFieldKind.Choice, "bx-bar-chart")
    }, text("AddSkill"));

    public static ClosedFieldGroup Languages(Func<string, string> text) => new(text("GroupLanguages"), text("GroupLanguagesText"), "bx-globe", new ClosedField[]
    {
        new("language", text("Language"), ClosedFieldKind.Choice, "bx-globe"),
        new("languageLevel", text("Level"), ClosedFieldKind.Choice, "bx-bar-chart")
    }, text("AddLanguage"));

    public static ClosedFieldGroup Certificates(Func<string, string> text) => new(text("GroupCertificates"), text("GroupCertificatesText"), "bx-award", new ClosedField[]
    {
        new("certificateName", text("CertificateName"), ClosedFieldKind.Text, "bx-award", 4),
        new("certificateIssuer", text("CertificateIssuer"), ClosedFieldKind.Text, "bx-buildings", 4),
        new("certificateExpiry", text("ValidUntil"), ClosedFieldKind.Date, "bx-calendar", 4)
    }, text("AddCertificate"));

    public static ClosedFieldGroup Documents(Func<string, string> text) => new(text("GroupDocuments"), text("GroupDocumentsText"), "bx-paperclip", new ClosedField[]
    {
        new("documentType", text("DocumentType"), ClosedFieldKind.Choice, "bx-file"),
        new("documentExpiry", text("ValidUntil"), ClosedFieldKind.Date, "bx-calendar")
    }, text("AddFile"));

    // The four cards of the profile alone. An employee who has not started or has left has none of them.

    public static ClosedFieldGroup Departure(Func<string, string> text) => new(text("GroupDeparture"), text("GroupDepartureText"), "bx-log-out", new ClosedField[]
    {
        new("noticeDate", text("NoticeDate"), ClosedFieldKind.Date, "bx-calendar"),
        new("lastWorkingDay", text("LastWorkingDay"), ClosedFieldKind.Date, "bx-calendar"),
        new("departureReason", text("DepartureReason"), ClosedFieldKind.Choice, "bx-list-ul"),
        new("rehire", text("Rehire"), ClosedFieldKind.Choice, "bx-check-circle")
    });

    public static ClosedFieldGroup ExitInterview(Func<string, string> text) => new(text("GroupExitInterview"), text("GroupExitInterviewText"), "bx-group", new ClosedField[]
    {
        new("interviewDate", text("InterviewDate"), ClosedFieldKind.Date, "bx-calendar"),
        new("newWorkplace", text("NewWorkplace"), ClosedFieldKind.Text, "bx-buildings"),
        new("leavePaid", text("LeavePaid"), ClosedFieldKind.Choice, "bx-check-circle"),
        new("feedback", text("Feedback"), ClosedFieldKind.LongText, "bx-detail")
    });

    public static ClosedFieldGroup Leave(Func<string, string> text) => new(text("GroupLeave"), text("GroupLeaveText"), "bx-calendar", new ClosedField[]
    {
        new("leaveBalance", text("LeaveBalance"), ClosedFieldKind.Text, "bx-calendar"),
        new("leaveApprover", text("LeaveApprover"), ClosedFieldKind.Text, "bx-user-check"),
        new("holidayCalendar", text("HolidayCalendar"), ClosedFieldKind.Text, "bx-globe")
    });

    public static ClosedFieldGroup Items(Func<string, string> text) => new(text("GroupItems"), text("GroupItemsText"), "bx-laptop", new ClosedField[]
    {
        new("item", text("Item"), ClosedFieldKind.Text, "bx-laptop"),
        new("serialNumber", text("SerialNumber"), ClosedFieldKind.Text, "bx-hash"),
        new("issuedOn", text("IssuedOn"), ClosedFieldKind.Date, "bx-calendar"),
        new("returnedOn", text("ReturnedOn"), ClosedFieldKind.Date, "bx-calendar")
    });
}
