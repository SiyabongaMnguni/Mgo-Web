using System;
using System.Collections.Generic;
using System.Linq;

namespace Mgobhozi_Web_System.HelperClasses
{
    /// <summary>
    /// Prototype location data: Province -> City -> Suburbs.
    /// One source of truth for Register, Member Profile and any later page.
    /// </summary>
    public static class LocationHelper
    {
        private static readonly Dictionary<string, Dictionary<string, string[]>> Data =
            new Dictionary<string, Dictionary<string, string[]>>(StringComparer.Ordinal)
            {
                ["Eastern Cape"] = new Dictionary<string, string[]>
                {
                    ["Gqeberha"] = new[] { "Walmer", "Summerstrand", "Newton Park" },
                    ["East London"] = new[] { "Vincent", "Nahoon", "Beacon Bay" }
                },
                ["Free State"] = new Dictionary<string, string[]>
                {
                    ["Bloemfontein"] = new[] { "Westdene", "Brandwag", "Langenhoven Park" },
                    ["Welkom"] = new[] { "Doorn", "Dagbreek", "Riebeeckstad" }
                },
                ["Gauteng"] = new Dictionary<string, string[]>
                {
                    ["Johannesburg"] = new[] { "Sandton", "Rosebank", "Soweto" },
                    ["Pretoria"] = new[] { "Hatfield", "Centurion", "Brooklyn" }
                },
                ["KwaZulu-Natal"] = new Dictionary<string, string[]>
                {
                    ["Durban"] = new[] { "Umhlanga", "Morningside", "Berea" },
                    ["Pietermaritzburg"] = new[] { "Scottsville", "Hilton", "Wembley" }
                },
                ["Limpopo"] = new Dictionary<string, string[]>
                {
                    ["Polokwane"] = new[] { "Bendor", "Fauna Park", "Flora Park" },
                    ["Thohoyandou"] = new[] { "Block A", "Block B", "Block C" }
                },
                ["Mpumalanga"] = new Dictionary<string, string[]>
                {
                    ["Mbombela"] = new[] { "Riverside", "West Acres", "Sonheuwel" },
                    ["eMalahleni"] = new[] { "Reyno Ridge", "Hoeveld", "Model Park" }
                },
                ["North West"] = new Dictionary<string, string[]>
                {
                    ["Rustenburg"] = new[] { "Cashan", "Waterfall East", "Safari Gardens" },
                    ["Mahikeng"] = new[] { "Golf View", "Riviera Park", "Mmabatho" }
                },
                ["Northern Cape"] = new Dictionary<string, string[]>
                {
                    ["Kimberley"] = new[] { "Hadison Park", "Kimdustria", "Monument Heights" },
                    ["Upington"] = new[] { "Rosedale", "Dallas", "Progress" }
                },
                ["Western Cape"] = new Dictionary<string, string[]>
                {
                    ["Cape Town"] = new[] { "Sea Point", "Claremont", "Bellville" },
                    ["Stellenbosch"] = new[] { "Die Boord", "Dalsig", "Paradyskloof" }
                }
            };

        public static IEnumerable<string> GetCities(string province)
        {
            Dictionary<string, string[]> cities;
            if (!string.IsNullOrEmpty(province) && Data.TryGetValue(province, out cities))
                return cities.Keys;
            return Enumerable.Empty<string>();
        }

        public static IEnumerable<string> GetSuburbs(string province, string city)
        {
            Dictionary<string, string[]> cities;
            string[] suburbs;
            if (!string.IsNullOrEmpty(province) && !string.IsNullOrEmpty(city) &&
                Data.TryGetValue(province, out cities) && cities.TryGetValue(city, out suburbs))
                return suburbs;
            return Enumerable.Empty<string>();
        }

        /// <summary>
        /// Server-side check that the city belongs to the province and the suburb
        /// belongs to that city. Use this even though the dropdowns are cascading.
        /// </summary>
        public static bool IsValid(string province, string city, string suburb, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(province))
            {
                error = "Province is required.";
                return false;
            }

            if (!GetCities(province).Contains(city ?? "", StringComparer.Ordinal))
            {
                error = "The selected city does not belong to the selected province.";
                return false;
            }

            if (!GetSuburbs(province, city).Contains(suburb ?? "", StringComparer.Ordinal))
            {
                error = "The selected suburb does not belong to the selected city.";
                return false;
            }

            return true;
        }
    }
}