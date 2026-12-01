using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FinalProject1.Models;
public enum Genders
{
    Male,
    Female,
    Other
}
public enum Country
{
    Afghanistan,
    Albania,
    Algeria,
    Andorra,
    Angola,
    Argentina,
    Armenia,
    Australia,
    Austria,
    Azerbaijan,
    Bahamas,
    Bahrain,
    Bangladesh,
    Barbados,
    Belarus,
    Belgium,
    Belize,
    Benin,
    Bhutan,
    Bolivia,
    BosniaHerzegovina,
    Botswana,
    Brazil,
    Brunei,
    Bulgaria,
    Burundi,
    Cambodia,
    Cameroon,
    Canada,
    CentralAfricanRepublic,
    Chad,
    Chile,
    China,
    Colombia,
    Comoros,
    CostaRica,
    CôtedIvoire,
    Croatia,
    Cuba,
    Cyprus,
    CzechRepublic,
    Denmark,
    Djibouti,
    Dominica,
    Ecuador,
    Egypt,
    ElSalvador,
    Eritrea,
    Estonia,
    Eswatini,
    Ethiopia,
    Fiji,
    Finland,
    France,
    Gabon,
    Gambia,
    Georgia,
    Germany,
    Ghana,
    Greece,
    Grenada,
    Guatemala,
    Guinea,
    Guyana,
    Haiti,
    Honduras,
    Hungary,
    Iceland,
    India,
    Indonesia,
    Iran,
    Iraq,
    Ireland,
    Israel,
    Italy,
    Jamaica,
    Japan,
    Jordan,
    Kazakhstan,
    Kenya,
    Kiribati,
    Kuwait,
    Kyrgyzstan,
    Laos,
    Latvia,
    Lebanon,
    Lesotho,
    Liberia,
    Libya,
    Liechtenstein,
    Lithuania,
    Luxembourg,
    Madagascar,
    Malawi,
    Malaysia,
    Maldives,
    Mali,
    Malta,
    Mauritania,
    Mauritius,
    Mexico,
    Micronesia,
    Moldova,
    Monaco,
    Mongolia,
    Montenegro,
    Morocco,
    Mozambique,
    Myanmar,
    Namibia,
    Nepal,
    Netherlands,
    NewZealand,
    Nicaragua,
    Niger,
    Nigeria,
    NorthKorea,
    NorthMacedonia,
    Norway,
    Oman,
    Pakistan,
    Palau,
    Panama,
    PapuaNewGuinea,
    Paraguay,
    Peru,
    Philippines,
    Poland,
    Portugal,
    Qatar,
    Romania,
    Russia,
    Rwanda,
    SaudiArabia,
    Serbia,
    Singapore,
    Slovakia,
    Slovenia,
    Somalia,
    SouthAfrica,
    SouthKorea,
    SouthSudan,
    Spain,
    SriLanka,
    Sudan,
    Suriname,
    Sweden,
    Switzerland,
    Syria,
    Tajikistan,
    Tanzania,
    Thailand,
    Togo,
    Tonga,
    Tunisia,
    Turkey,
    Turkmenistan,
    Tuvalu,
    Uganda,
    Ukraine,
    UAE,
    UK,
    USA,
    Uruguay,
    Uzbekistan,
    Vanuatu,
    Venezuela,
    Vietnam,
    Yemen,
    Zambia,
    Zimbabwe
}

internal class SignUp
{
    /// <summary>
    /// The identifier used for instances.
    /// </summary>
    private static int id = 1;

    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    public int Id { get; set; } = id++;

    /// <summary>
    /// Gets or sets the username associated with the account.
    /// </summary>
    /// <remarks>Required; must contain at least three characters.</remarks>
    [JsonRequired]
    [Required(ErrorMessage = "Username Is Required!")]
    [MinLength(3, ErrorMessage = "Username Must Be At Least 3 Characters Long!")]
    public string? Username { get; set; }

    /// <summary>
    /// Gets or sets the email address.
    /// </summary>
    [JsonRequired]
    [Required(ErrorMessage = "Email Is Required!")]
    [EmailAddress(ErrorMessage = "Invalid Email Address!")]
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the phone number.
    /// </summary>
    [JsonRequired]
    [Required(ErrorMessage = "Phone Number Is Required!")]
    [RegularExpression(@"^\+?[0-9]{7,15}$",ErrorMessage = "Invalid Phone Number!")]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the ZIP code.
    /// </summary>
    [JsonRequired]
    [Range(1, 999999, ErrorMessage = "Invalid ZIP Code!")]
    public int ZIPCode { get; set; }

    /// <summary>
    /// Gets the person's age in years based on their birth date.
    /// </summary>
    /// <remarks>The age is calculated from the current date and is adjusted until the birth date has
    /// passed.</remarks>
    [JsonIgnore]
    public int Age
    {
        get
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            int age = today.Year - BirthDate.Year;

            if (today < BirthDate.AddYears(age))
            {
                age--;
            }

            return age;
        }
    }
    
    /// <summary>
    /// The hashed password associated with the bank card.
    /// </summary>
    [JsonRequired]
    public string? PasswordHash { get; set; }

    /// <summary>
    /// Gets or sets the gender.
    /// </summary>
    [JsonRequired]
    [EnumDataType(typeof(Genders))]
    public Genders Gender { get; set; }

    /// <summary>
    /// Gets or sets the birth date.
    /// </summary>
    [JsonRequired]
    public DateOnly BirthDate { get; set; }
    
    /// <summary>
    /// Gets or sets the address.
    /// </summary>
    [JsonRequired]
    [Required(ErrorMessage = "Address Is Required!")]
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the country associated with the bank card.
    /// </summary>
    [JsonRequired]
    [EnumDataType(typeof(Country))]
    public Country Country { get; set; }

    /// <summary>
    /// Initializes a new sign-up request.
    /// </summary>
    /// <param name="username">The username.</param>
    /// <param name="email">The email address.</param>
    /// <param name="phonenumber">The phone number.</param>
    /// <param name="zipcode">The ZIP code.</param>
    /// <param name="passwordhash">The hashed password.</param>
    /// <param name="gender">The gender.</param>
    /// <param name="birthdate">The birth date.</param>
    /// <param name="address">The address.</param>
    /// <param name="country">The country.</param>
    public SignUp(string username, string email, string phonenumber, int zipcode,
        string passwordhash, Genders gender, DateOnly birthdate, string address, Country country)
    {
        this.Username = username;
        this.Email = email;
        this.PhoneNumber = phonenumber;
        this.ZIPCode = zipcode;
        this.PasswordHash = passwordhash;
        this.Gender = gender;
        this.BirthDate = birthdate;
        this.Address = address;
        this.Country = country;
        Console.WriteLine($"Id: {Id}, Username: {username}, Email: {email}, Phone Number: {phonenumber}, ZIP Code: {zipcode}," +
            $"Password Hash: {passwordhash}, Gender: {gender}, Birth Date: {birthdate}, Address: {address}, Country: {country}");
    }
    /// <summary>
    /// Returns a string that represents the sign-up information.
    /// </summary>
    /// <returns>A string containing the sign-up details.</returns>
    public override string ToString()
    {
        return $"Sign Up Information: Id: {Id}, Username: {Username}, Email: {Email}, Phone Number: {PhoneNumber}, ZIP Code: {ZIPCode}, Age: {Age} Password Hash: {PasswordHash}, Gender: {Gender}, Birth Date: {BirthDate}, Address: {Address}, Country: {Country}";
    }
}
