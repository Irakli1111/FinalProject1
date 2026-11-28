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
    private static int id = 1;

    public int Id { get; set; } = id++;

    public string? Username { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public int ZIPCode { get; set; }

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

    public string? PasswordHash { get; set; }

    public Genders Gender { get; set; }

    public DateOnly BirthDate { get; set; }

    public string? Address { get; set; }

    public Country Country { get; set; }

    public SignUp(string username, string email, string phonenumber, int zipcode, string passwordhash, Genders gender, DateOnly birthdate, string address, Country country)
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
    public override string ToString()
    {
        return $"Sign Up Information: Id: {Id}, Username: {Username}, Email: {Email}, Phone Number: {PhoneNumber}, ZIP Code: {ZIPCode}, Age: {Age} Password Hash: {PasswordHash}, Gender: {Gender}, Birth Date: {BirthDate}, Address: {Address}, Country: {Country}";
    }
}
