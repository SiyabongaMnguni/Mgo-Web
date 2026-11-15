using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class MemberProfile : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!MemberSession.IsLoggedIn)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            const string query = @"
                SELECT MemberID, FirstName, LastName, PhoneNumber, AlternativePhoneNumber,
                       EmailAddress, IDNumber, DateOfBirth, Gender, DateJoined,
                       MembershipStatus, CreditScore, DateUpdated,
                       Province, City, Surburb, StreetName, StreetNumber, HouseNumber,
                       PostalCode, MaritalStatus, Occupation, Income
                FROM MEMBER
                WHERE MemberID = @MemberID";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = MemberSession.MemberID;
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        ShowError("We couldn't find your member record.");
                        return;
                    }

                    // Read-only fields
                    MemberIdText.Text = reader["MemberID"].ToString();
                    IdNumberText.Text = reader["IDNumber"].ToString();
                    DateOfBirthText.Text = Convert.ToDateTime(reader["DateOfBirth"]).ToString("dd MMM yyyy");
                    GenderText.Text = reader["Gender"] == DBNull.Value ? "-" : reader["Gender"].ToString();
                    DateJoinedText.Text = Convert.ToDateTime(reader["DateJoined"]).ToString("dd MMM yyyy");
                    MembershipStatusText.Text = reader["MembershipStatus"] == DBNull.Value ? "-" : reader["MembershipStatus"].ToString();
                    CreditScoreText.Text = reader["CreditScore"].ToString();
                    DateUpdatedText.Text = reader["DateUpdated"] == DBNull.Value
                        ? "-" : Convert.ToDateTime(reader["DateUpdated"]).ToString("dd MMM yyyy");

                    // Editable fields
                    FirstNameInput.Text = reader["FirstName"].ToString();
                    LastNameInput.Text = reader["LastName"].ToString();
                    PhoneInput.Text = reader["PhoneNumber"].ToString();       // the page script formats this as 082 123 4567
                    AltPhoneInput.Text = reader["AlternativePhoneNumber"] == DBNull.Value ? "" : reader["AlternativePhoneNumber"].ToString();
                    EmailInput.Text = reader["EmailAddress"] == DBNull.Value ? "" : reader["EmailAddress"].ToString();

                    // Address: province, then the cities for it, then the suburbs for that city.
                    // If a saved value isn't in the hardcoded list, that dropdown stays on its
                    // prompt and the member picks again.
                    string province = reader["Province"] == DBNull.Value ? "" : reader["Province"].ToString();
                    string city = reader["City"] == DBNull.Value ? "" : reader["City"].ToString();
                    string suburb = reader["Surburb"] == DBNull.Value ? "" : reader["Surburb"].ToString();

                    SelectIfExists(ProvinceDropDown, province);
                    FillCities(ProvinceDropDown.SelectedValue, city);
                    FillSuburbs(ProvinceDropDown.SelectedValue, CityDropDown.SelectedValue, suburb);

                    StreetNameInput.Text = reader["StreetName"] == DBNull.Value ? "" : reader["StreetName"].ToString();
                    StreetNumberInput.Text = reader["StreetNumber"] == DBNull.Value ? "" : reader["StreetNumber"].ToString();
                    HouseNumberInput.Text = reader["HouseNumber"] == DBNull.Value ? "" : reader["HouseNumber"].ToString();
                    PostalCodeInput.Text = reader["PostalCode"] == DBNull.Value ? "" : reader["PostalCode"].ToString();

                    SelectIfExists(MaritalStatusDropDown, reader["MaritalStatus"] == DBNull.Value ? "" : reader["MaritalStatus"].ToString());
                    SelectIfExists(OccupationDropDown, reader["Occupation"] == DBNull.Value ? "" : reader["Occupation"].ToString());
                    IncomeInput.Text = reader["Income"] == DBNull.Value ? "" : Convert.ToDecimal(reader["Income"]).ToString("0.##");
                }
            }
        }

        // ---------- Cascading Province -> City -> Suburb ----------

        protected void ProvinceDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillCities(ProvinceDropDown.SelectedValue);
            Reset(SuburbDropDown, "Select a city first");
        }

        protected void CityDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillSuburbs(ProvinceDropDown.SelectedValue, CityDropDown.SelectedValue);
        }

        private void FillCities(string province, string selected = null)
        {
            var cities = LocationHelper.GetCities(province).ToList();
            if (cities.Count == 0)
            {
                Reset(CityDropDown, "Select a province first");
                Reset(SuburbDropDown, "Select a city first");
                return;
            }
            Fill(CityDropDown, "Select city", cities, selected);
        }

        private void FillSuburbs(string province, string city, string selected = null)
        {
            var suburbs = LocationHelper.GetSuburbs(province, city).ToList();
            if (suburbs.Count == 0)
            {
                Reset(SuburbDropDown, "Select a city first");
                return;
            }
            Fill(SuburbDropDown, "Select suburb", suburbs, selected);
        }

        private static void Fill(DropDownList list, string prompt, IEnumerable<string> items, string selected)
        {
            list.Items.Clear();
            list.Items.Add(new ListItem(prompt, ""));
            foreach (var item in items) list.Items.Add(new ListItem(item, item));
            list.Enabled = true;

            var match = list.Items.FindByValue(selected ?? "");
            if (match != null) list.SelectedValue = match.Value;
        }

        private static void Reset(DropDownList list, string prompt)
        {
            list.Items.Clear();
            list.Items.Add(new ListItem(prompt, ""));
            list.Enabled = false;
        }

        private static void SelectIfExists(DropDownList list, string value)
        {
            var match = list.Items.FindByValue(value ?? "");
            if (match != null) list.SelectedValue = match.Value;
        }

        // ---------- Save ----------

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string err;
            string normalizedEmail;
            var errors = new StringBuilder();

            if (!ValidationHelper.ValidateEmail(EmailInput.Text, out normalizedEmail, out err))
                errors.AppendLine(err);

            if (!ValidationHelper.ValidateName(FirstNameInput.Text, "First name", out err))
                errors.AppendLine(err);

            if (!ValidationHelper.ValidateName(LastNameInput.Text, "Last name", out err))
                errors.AppendLine(err);

            if (!ValidationHelper.ValidateSAPhone(PhoneInput.Text, true, out err))
                errors.AppendLine(err);

            if (!ValidationHelper.ValidateSAPhone(AltPhoneInput.Text, false, out err))
                errors.AppendLine(err);

            // Province, city and suburb must be consistent with each other
            if (!LocationHelper.IsValid(ProvinceDropDown.SelectedValue, CityDropDown.SelectedValue,
                    SuburbDropDown.SelectedValue, out err))
                errors.AppendLine(err);

            if (!ValidationHelper.ValidateStreetName(StreetNameInput.Text, out err))
                errors.AppendLine(err);

            if (!ValidationHelper.ValidatePositiveInteger(StreetNumberInput.Text, "Street number", out err))
                errors.AppendLine(err);

            if (!ValidationHelper.ValidatePositiveInteger(HouseNumberInput.Text, "House number", out err))
                errors.AppendLine(err);

            if (!ValidationHelper.ValidatePostalCode(PostalCodeInput.Text, out err))
                errors.AppendLine(err);

            if (string.IsNullOrEmpty(OccupationDropDown.SelectedValue))
                errors.AppendLine("Occupation is required.");

            if (!ValidationHelper.ValidateAmount(IncomeInput.Text, "Income", out err))
                errors.AppendLine(err);

            if (errors.Length > 0)
            {
                ShowError(errors.ToString().Replace(Environment.NewLine, "<br/>"));
                return;
            }

            // Store digits only, so the display mask spaces never reach the database
            string phone = Regex.Replace(PhoneInput.Text, @"\D", "");
            string altPhone = Regex.Replace(AltPhoneInput.Text, @"\D", "");

            // The values being saved, in the same form the database stores them.
            // Compared with what is in the database to see whether anything really changed.
            var after = new ProfileSnapshot
            {
                FirstName = FirstNameInput.Text.Trim(),
                LastName = LastNameInput.Text.Trim(),
                Phone = phone,
                AltPhone = altPhone,
                Email = normalizedEmail,
                Province = ProvinceDropDown.SelectedValue,
                City = CityDropDown.SelectedValue,
                Suburb = SuburbDropDown.SelectedValue,
                StreetName = StreetNameInput.Text.Trim(),
                StreetNumber = int.Parse(StreetNumberInput.Text.Trim()).ToString(),
                HouseNumber = int.Parse(HouseNumberInput.Text.Trim()).ToString(),
                PostalCode = PostalCodeInput.Text.Trim(),
                MaritalStatus = MaritalStatusDropDown.SelectedValue ?? "",
                Occupation = OccupationDropDown.SelectedValue,
                Income = Convert.ToDecimal(IncomeInput.Text.Trim())
            };

            const string query = @"
                UPDATE MEMBER SET
                    FirstName = @FirstName,
                    LastName = @LastName,
                    PhoneNumber = @PhoneNumber,
                    AlternativePhoneNumber = @AlternativePhoneNumber,
                    EmailAddress = @EmailAddress,
                    Province = @Province,
                    City = @City,
                    Surburb = @Surburb,
                    StreetName = @StreetName,
                    StreetNumber = @StreetNumber,
                    HouseNumber = @HouseNumber,
                    PostalCode = @PostalCode,
                    MaritalStatus = @MaritalStatus,
                    Occupation = @Occupation,
                    Income = @Income,
                    DateUpdated = @DateUpdated
                WHERE MemberID = @MemberID";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = MemberSession.MemberID;
                cmd.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = FirstNameInput.Text.Trim();
                cmd.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = LastNameInput.Text.Trim();
                cmd.Parameters.Add("@PhoneNumber", SqlDbType.VarChar, 50).Value = phone;
                cmd.Parameters.Add("@AlternativePhoneNumber", SqlDbType.VarChar, 50).Value =
                    altPhone.Length == 0 ? (object)DBNull.Value : altPhone;
                cmd.Parameters.Add("@EmailAddress", SqlDbType.VarChar, 50).Value = normalizedEmail;
                cmd.Parameters.Add("@Province", SqlDbType.VarChar, 50).Value = ProvinceDropDown.SelectedValue;
                cmd.Parameters.Add("@City", SqlDbType.VarChar, 50).Value = CityDropDown.SelectedValue;
                cmd.Parameters.Add("@Surburb", SqlDbType.VarChar, 50).Value = SuburbDropDown.SelectedValue;
                cmd.Parameters.Add("@StreetName", SqlDbType.VarChar, 50).Value = StreetNameInput.Text.Trim();
                cmd.Parameters.Add("@StreetNumber", SqlDbType.Int).Value = int.Parse(StreetNumberInput.Text.Trim());
                cmd.Parameters.Add("@HouseNumber", SqlDbType.Int).Value = int.Parse(HouseNumberInput.Text.Trim());
                cmd.Parameters.Add("@PostalCode", SqlDbType.VarChar, 50).Value = PostalCodeInput.Text.Trim();
                cmd.Parameters.Add("@MaritalStatus", SqlDbType.VarChar, 50).Value =
                    string.IsNullOrWhiteSpace(MaritalStatusDropDown.SelectedValue) ? (object)DBNull.Value : MaritalStatusDropDown.SelectedValue;
                cmd.Parameters.Add("@Occupation", SqlDbType.VarChar, 50).Value = OccupationDropDown.SelectedValue;
                cmd.Parameters.Add("@Income", SqlDbType.Decimal).Value = Convert.ToDecimal(IncomeInput.Text.Trim());
                cmd.Parameters.Add("@DateUpdated", SqlDbType.Date).Value = DateTime.Today;

                try
                {
                    conn.Open();

                    // What the member had before this save, read before the UPDATE runs
                    ProfileSnapshot before = ReadCurrentProfile(conn);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows != 1)
                    {
                        ShowError("We couldn't find your member record, so nothing was saved.");
                        return;
                    }

                    SuccessPanel.Visible = true;
                    ErrorPanel.Visible = false;

                    // Email only when something really changed, so pressing Save
                    // without editing anything doesn't send a pointless message
                    if (before == null || !before.SameAs(after))
                    {
                        string emailIssue = NotifyProfileUpdated(
                            before == null ? "" : before.Email, after.Email, after.FirstName);

                        if (emailIssue != null)
                        {
                            // The changes are saved. Say clearly that only the email failed.
                            ErrorMessage.Text =
                                "Your changes were saved, but we couldn't send the confirmation email because " +
                                emailIssue + ".";
                            ErrorPanel.Visible = true;
                        }
                    }

                    LoadProfile(); // refresh read-only "Last updated" and confirm saved values
                }
                catch (Exception ex)
                {
                    ShowError("We couldn't save your changes: " + ex.Message);
                }
            }
        }

        // ---------- Profile update email ----------

        // Returns null when the email service accepted every message, otherwise a short
        // reason for the page to show. It never throws, because by the time it runs
        // the changes are already saved.
        private string NotifyProfileUpdated(string oldEmail, string newEmail, string firstName)
        {
            try
            {
                string today = DateTime.Now.ToString("dd MMM yyyy");
                bool allSent = true;

                // Always tell the member, at the address now on their profile
                if (!HelperClasses.EmailService.SendMemberUpdatedEmail(newEmail, firstName, today))
                {
                    System.Diagnostics.Trace.TraceWarning("Profile update email failed: " + HelperClasses.EmailService.LastError);
                    allSent = false;
                }

                // If the email address itself was changed, also warn the OLD address.
                // If someone else changed it, the real owner finds out here.
                if (!string.IsNullOrWhiteSpace(oldEmail) &&
                    !string.Equals(oldEmail, newEmail, StringComparison.OrdinalIgnoreCase))
                {
                    if (!HelperClasses.EmailService.SendMemberUpdatedEmail(oldEmail, firstName, today))
                    {
                        System.Diagnostics.Trace.TraceWarning("Profile update email (old address) failed: " + HelperClasses.EmailService.LastError);
                        allSent = false;
                    }
                }

                return allSent ? null : "the email service did not accept the message";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("Profile update email failed: " + ex);
                return "of a problem sending email";
            }
        }

        private ProfileSnapshot ReadCurrentProfile(SqlConnection conn)
        {
            using (var cmd = new SqlCommand(@"
                SELECT FirstName, LastName, PhoneNumber, AlternativePhoneNumber, EmailAddress,
                       Province, City, Surburb, StreetName, StreetNumber, HouseNumber,
                       PostalCode, MaritalStatus, Occupation, Income
                FROM MEMBER
                WHERE MemberID = @MemberID", conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = MemberSession.MemberID;

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    return new ProfileSnapshot
                    {
                        FirstName = Clean(reader["FirstName"]),
                        LastName = Clean(reader["LastName"]),
                        Phone = Clean(reader["PhoneNumber"]),
                        AltPhone = Clean(reader["AlternativePhoneNumber"]),
                        Email = Clean(reader["EmailAddress"]),
                        Province = Clean(reader["Province"]),
                        City = Clean(reader["City"]),
                        Suburb = Clean(reader["Surburb"]),
                        StreetName = Clean(reader["StreetName"]),
                        StreetNumber = Clean(reader["StreetNumber"]),
                        HouseNumber = Clean(reader["HouseNumber"]),
                        PostalCode = Clean(reader["PostalCode"]),
                        MaritalStatus = Clean(reader["MaritalStatus"]),
                        Occupation = Clean(reader["Occupation"]),
                        Income = reader["Income"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Income"])
                    };
                }
            }
        }

        private static string Clean(object value)
        {
            return value == null || value == DBNull.Value ? "" : value.ToString().Trim();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorPanel.Visible = true;
            SuccessPanel.Visible = false;
        }

        // The editable profile fields, used to tell whether a save changed anything
        private sealed class ProfileSnapshot
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public string AltPhone { get; set; }
            public string Email { get; set; }
            public string Province { get; set; }
            public string City { get; set; }
            public string Suburb { get; set; }
            public string StreetName { get; set; }
            public string StreetNumber { get; set; }
            public string HouseNumber { get; set; }
            public string PostalCode { get; set; }
            public string MaritalStatus { get; set; }
            public string Occupation { get; set; }
            public decimal Income { get; set; }

            public bool SameAs(ProfileSnapshot other)
            {
                return FirstName == other.FirstName
                    && LastName == other.LastName
                    // phone numbers compared as digits, so old values saved with spaces don't count as a change
                    && Digits(Phone) == Digits(other.Phone)
                    && Digits(AltPhone) == Digits(other.AltPhone)
                    && string.Equals(Email, other.Email, StringComparison.OrdinalIgnoreCase)
                    && Province == other.Province
                    && City == other.City
                    && Suburb == other.Suburb
                    && StreetName == other.StreetName
                    && StreetNumber == other.StreetNumber
                    && HouseNumber == other.HouseNumber
                    && PostalCode == other.PostalCode
                    && MaritalStatus == other.MaritalStatus
                    && Occupation == other.Occupation
                    // the Income column is decimal(8,0), so compare the rounded whole amounts
                    && Math.Round(Income, 0, MidpointRounding.AwayFromZero)
                       == Math.Round(other.Income, 0, MidpointRounding.AwayFromZero);
            }

            private static string Digits(string value)
            {
                return Regex.Replace(value ?? "", @"\D", "");
            }
        }
    }
}