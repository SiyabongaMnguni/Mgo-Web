
using System;
using System.Text.RegularExpressions;

namespace Mgobhozi_Web_System.HelperClasses
{
    public static class BeneficiaryIdentityValidator
    {
        public static bool Validate(
            string idNumber,
            string gender,
            DateTime selectedDateOfBirth,
            out string error)
        {
            error = "";

            DateTime idDateOfBirth;
            string idGender;

            if (!TryDecodeSAID(
                idNumber,
                out idDateOfBirth,
                out idGender,
                out error))
            {
                return false;
            }

            if (selectedDateOfBirth.Date !=
                idDateOfBirth.Date)
            {
                error =
                    "Date of birth does not match the " +
                    "South African ID number.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(gender))
            {
                error = "Please select a gender.";
                return false;
            }

            // SA ID encodes a male/female sex marker.
            // The Other option is retained for gender identity.
            if (gender != "Other" &&
                !gender.Equals(
                    idGender,
                    StringComparison.OrdinalIgnoreCase))
            {
                error =
                    "The selected gender does not match " +
                    "the marker encoded in the ID number.";
                return false;
            }

            return true;
        }

        public static bool TryDecodeSAID(
            string idNumber,
            out DateTime birthDate,
            out string idGender,
            out string error)
        {
            birthDate = DateTime.MinValue;
            idGender = "";
            error = "";

            if (string.IsNullOrWhiteSpace(idNumber))
            {
                error = "ID number is required.";
                return false;
            }

            idNumber = idNumber.Trim();

            if (!Regex.IsMatch(idNumber, @"^\d{13}$"))
            {
                error =
                    "South African ID number must contain " +
                    "exactly 13 digits.";
                return false;
            }

            if (!LuhnCheck(idNumber))
            {
                error =
                    "ID number failed checksum validation.";
                return false;
            }

            int year = int.Parse(idNumber.Substring(0, 2));
            int month = int.Parse(idNumber.Substring(2, 2));
            int day = int.Parse(idNumber.Substring(4, 2));

            int currentTwoDigitYear =
                DateTime.Today.Year % 100;

            int century =
                year <= currentTwoDigitYear ? 2000 : 1900;

            try
            {
                birthDate = new DateTime(
                    century + year, month, day);
            }
            catch (ArgumentOutOfRangeException)
            {
                error =
                    "ID number contains an invalid birth date.";
                return false;
            }

            if (birthDate > DateTime.Today)
            {
                error =
                    "Date of birth cannot be in the future.";
                return false;
            }

            int genderSequence = int.Parse(
                idNumber.Substring(6, 4));

            idGender = genderSequence < 5000
                ? "Female"
                : "Male";

            return true;
        }

        private static bool LuhnCheck(string value)
        {
            int sum = 0;

            bool doubleDigit = false;

            for (int i = value.Length - 1; i >= 0; i--)
            {
                int digit = value[i] - '0';

                if (doubleDigit)
                {
                    digit *= 2;

                    if (digit > 9)
                        digit -= 9;
                }

                sum += digit;

                doubleDigit = !doubleDigit;
            }

            return sum % 10 == 0;
        }

    }
}
