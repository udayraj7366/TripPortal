using TripPortal.Models;

namespace TripPortal.Data;

public static partial class DbSeeder
{
    private static List<Continent> GetContinents() =>
    [
        new() { Name = "Asia", Code = "AS", DisplayOrder = 1, Description = "Home to ancient civilizations, Himalayan peaks, tropical islands, and vibrant metropolises from India to Japan.", ImageUrl = "/images/destinations/taj-mahal.svg" },
        new() { Name = "Europe", Code = "EU", DisplayOrder = 2, Description = "Iconic capitals, Alpine valleys, Mediterranean islands, Renaissance art, and historic railways.", ImageUrl = "/images/destinations/world-paris.svg" },
        new() { Name = "North America", Code = "NA", DisplayOrder = 3, Description = "Dramatic national parks, cosmopolitan skylines, coastal resorts, and diverse cultural hubs.", ImageUrl = "/images/destinations/world-canyon.svg" },
        new() { Name = "South America", Code = "SA", DisplayOrder = 4, Description = "Andean citadels, Atlantic beaches, tango capitals, and unmatched biodiversity.", ImageUrl = "/images/destinations/world-coastal.svg" },
        new() { Name = "Africa", Code = "AF", DisplayOrder = 5, Description = "Ancient pyramids, world-renowned wildlife safaris, dramatic coastlines, and vibrant souks.", ImageUrl = "/images/destinations/world-desert.svg" },
        new() { Name = "Oceania", Code = "OC", DisplayOrder = 6, Description = "Harbor cities, alpine adventure capitals, coral reefs, and dramatic fjords.", ImageUrl = "/images/destinations/world-swiss.svg" }
    ];

    private static List<Country> GetCountries(Dictionary<string, int> cont) =>
    [
        // Asia
        new() { Name = "India", IsoCode = "IND", FlagEmoji = "🇮🇳", Capital = "New Delhi", CurrencyCode = "INR", CurrencyName = "Indian Rupee", BestTravelSeason = "October – March", Language = "Hindi, English & 22 Scheduled Languages", TouristInfo = "Incredible diversity spanning the Himalayas, sacred river plains, Bihar's ancient Buddhist & Jain heritage, royal Rajasthan forts, and tropical southern coastlines.", FamousAttractionsSummary = "Taj Mahal, Mahabodhi Temple (Bodh Gaya), Nalanda Ruins, Varanasi Ghats, Jaipur, Kerala Backwaters", ImageUrl = "/images/destinations/taj-mahal.svg", IsFeatured = true, ContinentId = cont["AS"] },
        new() { Name = "Japan", IsoCode = "JPN", FlagEmoji = "🇯🇵", Capital = "Tokyo", CurrencyCode = "JPY", CurrencyName = "Japanese Yen", BestTravelSeason = "March – May & October – November", Language = "Japanese", TouristInfo = "Seamless blend of centuries-old shrines, Mount Fuji landscapes, bullet trains, and neon districts.", FamousAttractionsSummary = "Tokyo Shibuya & Senso-ji, Kyoto Fushimi Inari, Mount Fuji", ImageUrl = "/images/destinations/world-japan.svg", IsFeatured = true, ContinentId = cont["AS"] },
        new() { Name = "Thailand", IsoCode = "THA", FlagEmoji = "🇹🇭", Capital = "Bangkok", CurrencyCode = "THB", CurrencyName = "Thai Baht", BestTravelSeason = "November – February", Language = "Thai", TouristInfo = "Golden temples, street food capitals, and Andaman Sea limestone islands.", FamousAttractionsSummary = "Grand Palace Bangkok, Phuket Beaches, Krabi Railay", ImageUrl = "/images/destinations/india-beach.svg", IsFeatured = true, ContinentId = cont["AS"] },
        new() { Name = "Singapore", IsoCode = "SGP", FlagEmoji = "🇸🇬", Capital = "Singapore", CurrencyCode = "SGD", CurrencyName = "Singapore Dollar", BestTravelSeason = "February – April", Language = "English, Malay, Mandarin, Tamil", TouristInfo = "Garden city-state celebrated for futuristic architecture, hawker culture, and island attractions.", FamousAttractionsSummary = "Marina Bay Sands, Gardens by the Bay, Sentosa Island", ImageUrl = "/images/destinations/world-city.svg", IsFeatured = true, ContinentId = cont["AS"] },
        new() { Name = "Indonesia", IsoCode = "IDN", FlagEmoji = "🇮🇩", Capital = "Jakarta", CurrencyCode = "IDR", CurrencyName = "Indonesian Rupiah", BestTravelSeason = "May – September", Language = "Indonesian", TouristInfo = "Archipelago of volcanic peaks, emerald rice terraces, and coastal temples.", FamousAttractionsSummary = "Bali Ubud Rice Terraces, Uluwatu Temple, Nusa Penida", ImageUrl = "/images/destinations/world-coastal.svg", IsFeatured = false, ContinentId = cont["AS"] },
        new() { Name = "Malaysia", IsoCode = "MYS", FlagEmoji = "🇲🇾", Capital = "Kuala Lumpur", CurrencyCode = "MYR", CurrencyName = "Malaysian Ringgit", BestTravelSeason = "December – February & June – August", Language = "Malay, English", TouristInfo = "Multicultural Southeast Asian hub featuring iconic twin skyscrapers, rainforests, and islands.", FamousAttractionsSummary = "Petronas Twin Towers, Batu Caves, Langkawi", ImageUrl = "/images/destinations/world-city.svg", IsFeatured = false, ContinentId = cont["AS"] },
        new() { Name = "United Arab Emirates", IsoCode = "ARE", FlagEmoji = "🇦🇪", Capital = "Abu Dhabi", CurrencyCode = "AED", CurrencyName = "UAE Dirham", BestTravelSeason = "November – March", Language = "Arabic, English", TouristInfo = "Record-breaking desert skylines, grand mosques, and Arabian Gulf hospitality.", FamousAttractionsSummary = "Burj Khalifa Dubai, Sheikh Zayed Grand Mosque Abu Dhabi", ImageUrl = "/images/destinations/world-desert.svg", IsFeatured = true, ContinentId = cont["AS"] },
        new() { Name = "Nepal", IsoCode = "NPL", FlagEmoji = "🇳🇵", Capital = "Kathmandu", CurrencyCode = "NPR", CurrencyName = "Nepalese Rupee", BestTravelSeason = "October – December & March – April", Language = "Nepali", TouristInfo = "Himalayan trekking capital with UNESCO Kathmandu Valley heritage and serene lakeside towns.", FamousAttractionsSummary = "Kathmandu Durbar Square, Pokhara Phewa Lake, Pashupatinath", ImageUrl = "/images/destinations/india-himalayas.svg", IsFeatured = false, ContinentId = cont["AS"] },
        new() { Name = "Maldives", IsoCode = "MDV", FlagEmoji = "🇲🇻", Capital = "Malé", CurrencyCode = "MVR", CurrencyName = "Maldivian Rufiyaa", BestTravelSeason = "November – April", Language = "Dhivehi, English", TouristInfo = "Coral atolls in the Indian Ocean renowned for turquoise lagoons and reef diving.", FamousAttractionsSummary = "Malé Atoll, Overwater Coral Reefs, Hulhumalé", ImageUrl = "/images/destinations/india-beach.svg", IsFeatured = false, ContinentId = cont["AS"] },

        // Europe
        new() { Name = "France", IsoCode = "FRA", FlagEmoji = "🇫🇷", Capital = "Paris", CurrencyCode = "EUR", CurrencyName = "Euro", BestTravelSeason = "April – June & September – October", Language = "French", TouristInfo = "World-leading art museums, historic boulevards, and culinary excellence.", FamousAttractionsSummary = "Eiffel Tower, Louvre Museum, Seine Riverfront", ImageUrl = "/images/destinations/world-paris.svg", IsFeatured = true, ContinentId = cont["EU"] },
        new() { Name = "Switzerland", IsoCode = "CHE", FlagEmoji = "🇨🇭", Capital = "Bern", CurrencyCode = "CHF", CurrencyName = "Swiss Franc", BestTravelSeason = "June – September & December – March", Language = "German, French, Italian, Romansh", TouristInfo = "Alpine peaks, glacier railways, crystal-clear lakes, and precision-run mountain towns.", FamousAttractionsSummary = "Interlaken Jungfrau Region, Zurich Old Town, Lake Lucerne", ImageUrl = "/images/destinations/world-swiss.svg", IsFeatured = true, ContinentId = cont["EU"] },
        new() { Name = "Italy", IsoCode = "ITA", FlagEmoji = "🇮🇹", Capital = "Rome", CurrencyCode = "EUR", CurrencyName = "Euro", BestTravelSeason = "April – June & September – October", Language = "Italian", TouristInfo = "Classical Roman monuments, canal cities, and timeless Mediterranean heritage.", FamousAttractionsSummary = "Rome Colosseum, Venice Grand Canal, St. Mark's Square", ImageUrl = "/images/destinations/world-paris.svg", IsFeatured = true, ContinentId = cont["EU"] },
        new() { Name = "United Kingdom", IsoCode = "GBR", FlagEmoji = "🇬🇧", Capital = "London", CurrencyCode = "GBP", CurrencyName = "Pound Sterling", BestTravelSeason = "May – September", Language = "English", TouristInfo = "Royal landmarks, world-class museums, West End culture, and historic architecture.", FamousAttractionsSummary = "Tower of London, Big Ben, British Museum", ImageUrl = "/images/destinations/world-city.svg", IsFeatured = false, ContinentId = cont["EU"] },
        new() { Name = "Germany", IsoCode = "DEU", FlagEmoji = "🇩🇪", Capital = "Berlin", CurrencyCode = "EUR", CurrencyName = "Euro", BestTravelSeason = "May – September", Language = "German", TouristInfo = "Modern history hubs, Museum Island, castles, and engineering heritage.", FamousAttractionsSummary = "Brandenburg Gate, Berlin Museum Island, East Side Gallery", ImageUrl = "/images/destinations/world-city.svg", IsFeatured = false, ContinentId = cont["EU"] },
        new() { Name = "Spain", IsoCode = "ESP", FlagEmoji = "🇪🇸", Capital = "Madrid", CurrencyCode = "EUR", CurrencyName = "Euro", BestTravelSeason = "April – June & September – October", Language = "Spanish, Catalan", TouristInfo = "Mediterranean architecture by Antoni Gaudí, lively plazas, and rich coastal culture.", FamousAttractionsSummary = "Sagrada Família Barcelona, Park Güell, Gothic Quarter", ImageUrl = "/images/destinations/world-coastal.svg", IsFeatured = false, ContinentId = cont["EU"] },
        new() { Name = "Greece", IsoCode = "GRC", FlagEmoji = "🇬🇷", Capital = "Athens", CurrencyCode = "EUR", CurrencyName = "Euro", BestTravelSeason = "May – October", Language = "Greek", TouristInfo = "Whitewashed Aegean cliff villages, volcanic calderas, and classical antiquity.", FamousAttractionsSummary = "Santorini Oia Caldera, Athens Acropolis", ImageUrl = "/images/destinations/world-coastal.svg", IsFeatured = false, ContinentId = cont["EU"] },
        new() { Name = "Netherlands", IsoCode = "NLD", FlagEmoji = "🇳🇱", Capital = "Amsterdam", CurrencyCode = "EUR", CurrencyName = "Euro", BestTravelSeason = "April – May & September", Language = "Dutch", TouristInfo = "UNESCO canal rings, cycling culture, tulip fields, and Dutch Golden Age museums.", FamousAttractionsSummary = "Amsterdam Canal Ring, Rijksmuseum, Van Gogh Museum", ImageUrl = "/images/destinations/world-city.svg", IsFeatured = false, ContinentId = cont["EU"] },

        // North America
        new() { Name = "United States", IsoCode = "USA", FlagEmoji = "🇺🇸", Capital = "Washington, D.C.", CurrencyCode = "USD", CurrencyName = "US Dollar", BestTravelSeason = "April – June & September – October", Language = "English", TouristInfo = "Iconic urban skylines, vast desert canyons, and entertainment capitals.", FamousAttractionsSummary = "New York Manhattan, Grand Canyon, Las Vegas Strip", ImageUrl = "/images/destinations/world-canyon.svg", IsFeatured = true, ContinentId = cont["NA"] },
        new() { Name = "Canada", IsoCode = "CAN", FlagEmoji = "🇨🇦", Capital = "Ottawa", CurrencyCode = "CAD", CurrencyName = "Canadian Dollar", BestTravelSeason = "June – September", Language = "English, French", TouristInfo = "Multicultural waterfront cities framed by lakes, rainforests, and mountain ranges.", FamousAttractionsSummary = "Toronto CN Tower, Vancouver Stanley Park", ImageUrl = "/images/destinations/world-swiss.svg", IsFeatured = false, ContinentId = cont["NA"] },
        new() { Name = "Mexico", IsoCode = "MEX", FlagEmoji = "🇲🇽", Capital = "Mexico City", CurrencyCode = "MXN", CurrencyName = "Mexican Peso", BestTravelSeason = "December – April", Language = "Spanish", TouristInfo = "Caribbean turquoise waters paired with ancient Mayan archaeological heritage.", FamousAttractionsSummary = "Cancun Coast, Chichén Itzá Day Excursions", ImageUrl = "/images/destinations/india-beach.svg", IsFeatured = false, ContinentId = cont["NA"] },

        // South America
        new() { Name = "Brazil", IsoCode = "BRA", FlagEmoji = "🇧🇷", Capital = "Brasília", CurrencyCode = "BRL", CurrencyName = "Brazilian Real", BestTravelSeason = "May – October", Language = "Portuguese", TouristInfo = "Dramatic granite peaks overlooking Atlantic beaches and vibrant samba heritage.", FamousAttractionsSummary = "Christ the Redeemer, Copacabana, Sugarloaf Mountain", ImageUrl = "/images/destinations/world-coastal.svg", IsFeatured = false, ContinentId = cont["SA"] },
        new() { Name = "Argentina", IsoCode = "ARG", FlagEmoji = "🇦🇷", Capital = "Buenos Aires", CurrencyCode = "ARS", CurrencyName = "Argentine Peso", BestTravelSeason = "March – May & September – November", Language = "Spanish", TouristInfo = "Cosmopolitan South American boulevards, historic cafes, and Patagonian gateways.", FamousAttractionsSummary = "Buenos Aires La Boca & Recoleta, Teatro Colón", ImageUrl = "/images/destinations/world-city.svg", IsFeatured = false, ContinentId = cont["SA"] },
        new() { Name = "Peru", IsoCode = "PER", FlagEmoji = "🇵🇪", Capital = "Lima", CurrencyCode = "PEN", CurrencyName = "Peruvian Sol", BestTravelSeason = "May – September", Language = "Spanish, Quechua", TouristInfo = "High-Andean Inca citadels, Sacred Valley terraces, and renowned gastronomy.", FamousAttractionsSummary = "Machu Picchu Citadel, Cusco Sacred Valley", ImageUrl = "/images/destinations/india-himalayas.svg", IsFeatured = true, ContinentId = cont["SA"] },

        // Africa
        new() { Name = "Egypt", IsoCode = "EGY", FlagEmoji = "🇪🇬", Capital = "Cairo", CurrencyCode = "EGP", CurrencyName = "Egyptian Pound", BestTravelSeason = "October – April", Language = "Arabic", TouristInfo = "Monumental pharaonic wonders along the Nile Valley and Giza plateau.", FamousAttractionsSummary = "Pyramids of Giza, Great Sphinx, Grand Egyptian Museum", ImageUrl = "/images/destinations/world-desert.svg", IsFeatured = true, ContinentId = cont["AF"] },
        new() { Name = "South Africa", IsoCode = "ZAF", FlagEmoji = "🇿🇦", Capital = "Pretoria / Cape Town", CurrencyCode = "ZAR", CurrencyName = "South African Rand", BestTravelSeason = "November – March", Language = "English, Zulu, Xhosa, Afrikaans", TouristInfo = "Table Mountain vistas, two-ocean coastlines, and wildlife reserves.", FamousAttractionsSummary = "Cape Town Table Mountain, Cape Point, V&A Waterfront", ImageUrl = "/images/destinations/world-coastal.svg", IsFeatured = false, ContinentId = cont["AF"] },
        new() { Name = "Kenya", IsoCode = "KEN", FlagEmoji = "🇰🇪", Capital = "Nairobi", CurrencyCode = "KES", CurrencyName = "Kenyan Shilling", BestTravelSeason = "July – October & January – February", Language = "Swahili, English", TouristInfo = "Premier East African savannah safaris and Great Migration wildlife corridors.", FamousAttractionsSummary = "Maasai Mara National Reserve, Nairobi National Park", ImageUrl = "/images/destinations/bihar-wildlife.svg", IsFeatured = false, ContinentId = cont["AF"] },
        new() { Name = "Morocco", IsoCode = "MAR", FlagEmoji = "🇲🇦", Capital = "Rabat", CurrencyCode = "MAD", CurrencyName = "Moroccan Dirham", BestTravelSeason = "March – May & September – November", Language = "Arabic, Amazigh, French", TouristInfo = "Imperial medinas, terracotta architecture, Atlas Mountain backdrops, and craft souks.", FamousAttractionsSummary = "Marrakech Jemaa el-Fnaa, Bahia Palace, Majorelle Garden", ImageUrl = "/images/destinations/world-desert.svg", IsFeatured = false, ContinentId = cont["AF"] },

        // Oceania
        new() { Name = "Australia", IsoCode = "AUS", FlagEmoji = "🇦🇺", Capital = "Canberra", CurrencyCode = "AUD", CurrencyName = "Australian Dollar", BestTravelSeason = "September – November & March – May", Language = "English", TouristInfo = "Iconic harbor architecture, coastal surf beaches, and vibrant cultural laneways.", FamousAttractionsSummary = "Sydney Opera House, Harbour Bridge, Melbourne Arts Precinct", ImageUrl = "/images/destinations/world-coastal.svg", IsFeatured = true, ContinentId = cont["OC"] },
        new() { Name = "New Zealand", IsoCode = "NZL", FlagEmoji = "🇳🇿", Capital = "Wellington", CurrencyCode = "NZD", CurrencyName = "New Zealand Dollar", BestTravelSeason = "December – February & March – May", Language = "English, Māori", TouristInfo = "Glacial lakes, Southern Alps peaks, and adventure sports capital.", FamousAttractionsSummary = "Queenstown Lake Wakatipu, Remarkables Range, Milford Sound Gateways", ImageUrl = "/images/destinations/world-swiss.svg", IsFeatured = false, ContinentId = cont["OC"] }
    ];

    private static List<State> GetStates(Dictionary<string, int> c) =>
    [
        // Indian States & Union Territories (Bihar strictly under India!)
        new() { Name = "Bihar", Code = "BR", Capital = "Patna", BestSeason = "October – March", IsFeatured = true, CountryId = c["IND"], ImageUrl = "/images/destinations/bihar-mahabodhi.svg", Description = "Cradle of Buddhism and Jainism, home to ancient Nalanda and Vikramshila universities, Mahabodhi Temple, Rajgir Hills, and Valmiki Tiger Reserve." },
        new() { Name = "Uttar Pradesh", Code = "UP", Capital = "Lucknow", BestSeason = "October – March", IsFeatured = true, CountryId = c["IND"], ImageUrl = "/images/destinations/taj-mahal.svg", Description = "Home to the Taj Mahal, Varanasi ghats, Ayodhya, Mathura-Vrindavan, Prayagraj Sangam, and Sarnath." },
        new() { Name = "Uttarakhand", Code = "UK", Capital = "Dehradun", BestSeason = "March – June & September – November", IsFeatured = true, CountryId = c["IND"], ImageUrl = "/images/destinations/india-himalayas.svg", Description = "Devbhoomi in the Himalayas featuring Rishikesh, Haridwar, Nainital, Mussoorie, Kedarnath, Badrinath, and Auli." },
        new() { Name = "Rajasthan", Code = "RJ", Capital = "Jaipur", BestSeason = "October – March", IsFeatured = true, CountryId = c["IND"], ImageUrl = "/images/destinations/india-palace.svg", Description = "Land of royal palaces, desert forts, pink-and-blue cities, and Thar Desert heritage." },
        new() { Name = "Himachal Pradesh", Code = "HP", Capital = "Shimla", BestSeason = "March – June & October – February", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/india-himalayas.svg", Description = "Scenic alpine valleys, cedar forests, hill stations, and Tibetan monasteries." },
        new() { Name = "Jammu and Kashmir", Code = "JK", Capital = "Srinagar / Jammu", IsFeatured = false, IsUnionTerritory = true, BestSeason = "April – October & December – February", CountryId = c["IND"], ImageUrl = "/images/destinations/world-swiss.svg", Description = "Dal Lake houseboats, alpine meadows of Gulmarg and Sonamarg, and Lidder Valley." },
        new() { Name = "Goa", Code = "GA", Capital = "Panaji", BestSeason = "November – February", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/india-beach.svg", Description = "Arabian Sea beaches, Portuguese heritage architecture, and Western Ghats waterfalls." },
        new() { Name = "Kerala", Code = "KL", Capital = "Thiruvananthapuram", BestSeason = "September – March", IsFeatured = true, CountryId = c["IND"], ImageUrl = "/images/destinations/india-backwaters.svg", Description = "God's Own Country featuring emerald backwaters, Munnar tea hills, and Spice Coast history." },
        new() { Name = "Ladakh", Code = "LA", Capital = "Leh", IsUnionTerritory = true, BestSeason = "May – September", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/india-himalayas.svg", Description = "High-altitude trans-Himalayan valleys, Pangong Lake, and ancient monasteries." },
        new() { Name = "West Bengal", Code = "WB", Capital = "Kolkata", BestSeason = "October – March", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/india-himalayas.svg", Description = "From the Himalayan tea hills of Darjeeling to rich cultural heritage." },
        new() { Name = "Meghalaya", Code = "ML", Capital = "Shillong", BestSeason = "October – May", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/bihar-waterfall.svg", Description = "Abode of Clouds famous for living root bridges, waterfalls, and limestone caves." },
        new() { Name = "Sikkim", Code = "SK", Capital = "Gangtok", BestSeason = "March – May & October – December", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/india-himalayas.svg", Description = "Eastern Himalayan jewel with Kanchenjunga vistas and serene monasteries." },
        new() { Name = "Andaman and Nicobar Islands", Code = "AN", Capital = "Port Blair", IsUnionTerritory = true, BestSeason = "November – April", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/india-beach.svg", Description = "Tropical Bay of Bengal islands with coral reefs, Radhanagar Beach, and historic Cellular Jail." },
        new() { Name = "Tamil Nadu", Code = "TN", Capital = "Chennai", BestSeason = "November – March", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/india-palace.svg", Description = "Dravidian temple architecture, coastal heritage, and Nilgiri hill stations." },
        new() { Name = "Karnataka", Code = "KA", Capital = "Bengaluru", BestSeason = "October – March", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/bihar-nalanda.svg", Description = "UNESCO Hampi ruins, royal Mysuru, and misty Coorg coffee estates." },
        new() { Name = "Maharashtra", Code = "MH", Capital = "Mumbai", BestSeason = "October – March", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/world-city.svg", Description = "Financial capital Mumbai, Ajanta-Ellora rock-cut caves, and Sahyadri hill forts." },
        new() { Name = "Gujarat", Code = "GJ", Capital = "Gandhinagar", BestSeason = "November – February", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/world-desert.svg", Description = "White desert Rann of Kutch, Gir Asiatic lions, and Statue of Unity." },
        new() { Name = "Odisha", Code = "OD", Capital = "Bhubaneswar", BestSeason = "October – March", IsFeatured = false, CountryId = c["IND"], ImageUrl = "/images/destinations/india-palace.svg", Description = "Kalinga temple architecture of Konark & Puri and Chilika coastal lagoon." },

        // International Regions / States (clean organizational regions per country)
        new() { Name = "Kanto & Chubu", Code = "JPK", Capital = "Tokyo", CountryId = c["JPN"] },
        new() { Name = "Kansai", Code = "JPKN", Capital = "Kyoto", CountryId = c["JPN"] },
        new() { Name = "Central & Southern Thailand", Code = "THCS", Capital = "Bangkok", CountryId = c["THA"] },
        new() { Name = "Singapore Central", Code = "SG01", Capital = "Singapore", CountryId = c["SGP"] },
        new() { Name = "Bali Province", Code = "IDBA", Capital = "Denpasar", CountryId = c["IDN"] },
        new() { Name = "Federal Territory", Code = "MYKL", Capital = "Kuala Lumpur", CountryId = c["MYS"] },
        new() { Name = "Dubai & Abu Dhabi Emirates", Code = "AE01", Capital = "Abu Dhabi", CountryId = c["ARE"] },
        new() { Name = "Bagmati & Gandaki", Code = "NP01", Capital = "Kathmandu", CountryId = c["NPL"] },
        new() { Name = "Kaafu Atoll", Code = "MV01", Capital = "Malé", CountryId = c["MDV"] },
        new() { Name = "Île-de-France", Code = "FR75", Capital = "Paris", CountryId = c["FRA"] },
        new() { Name = "Bernese Oberland & Zurich", Code = "CH01", Capital = "Bern", CountryId = c["CHE"] },
        new() { Name = "Lazio & Veneto", Code = "IT01", Capital = "Rome", CountryId = c["ITA"] },
        new() { Name = "Greater London", Code = "UKL", Capital = "London", CountryId = c["GBR"] },
        new() { Name = "Berlin State", Code = "DEB", Capital = "Berlin", CountryId = c["DEU"] },
        new() { Name = "Catalonia", Code = "ESCT", Capital = "Barcelona", CountryId = c["ESP"] },
        new() { Name = "South Aegean", Code = "GRSA", Capital = "Ermoupoli", CountryId = c["GRC"] },
        new() { Name = "North Holland", Code = "NLNH", Capital = "Haarlem", CountryId = c["NLD"] },
        new() { Name = "New York, Arizona & Nevada", Code = "US01", Capital = "Albany", CountryId = c["USA"] },
        new() { Name = "Ontario & British Columbia", Code = "CA01", Capital = "Toronto", CountryId = c["CAN"] },
        new() { Name = "Quintana Roo", Code = "MXQR", Capital = "Chetumal", CountryId = c["MEX"] },
        new() { Name = "Rio de Janeiro State", Code = "BRRJ", Capital = "Rio de Janeiro", CountryId = c["BRA"] },
        new() { Name = "Buenos Aires City", Code = "ARBA", Capital = "Buenos Aires", CountryId = c["ARG"] },
        new() { Name = "Cusco Region", Code = "PEC", Capital = "Cusco", CountryId = c["PER"] },
        new() { Name = "Giza Governorate", Code = "EGGZ", Capital = "Giza", CountryId = c["EGY"] },
        new() { Name = "Western Cape", Code = "ZAWC", Capital = "Cape Town", CountryId = c["ZAF"] },
        new() { Name = "Narok County", Code = "KENK", Capital = "Narok", CountryId = c["KEN"] },
        new() { Name = "Marrakech-Safi", Code = "MAMS", Capital = "Marrakech", CountryId = c["MAR"] },
        new() { Name = "New South Wales & Victoria", Code = "AU01", Capital = "Sydney", CountryId = c["AUS"] },
        new() { Name = "Otago", Code = "NZOT", Capital = "Dunedin", CountryId = c["NZL"] }
    ];

    private static List<City> GetCities(Dictionary<string, int> c, Dictionary<string, int> s)
    {
        int S(string iso, string stateName) => s[$"{c[iso]}:{stateName}"];
        var list = new List<City>
        {
            // Bihar Cities / Districts
            new() { Name = "Bodh Gaya", District = "Gaya", StateId = S("IND", "Bihar"), Latitude = 24.6961, Longitude = 84.9869, NearestRailwayStation = "Gaya Junction (16 km)", NearestAirport = "Gaya International Airport (12 km)" },
            new() { Name = "Gaya", District = "Gaya", StateId = S("IND", "Bihar"), Latitude = 24.7914, Longitude = 85.0002, NearestRailwayStation = "Gaya Junction", NearestAirport = "Gaya Airport (10 km)" },
            new() { Name = "Nalanda", District = "Nalanda", StateId = S("IND", "Bihar"), Latitude = 25.1357, Longitude = 85.4437, NearestRailwayStation = "Nalanda / Rajgir Railway Station", NearestAirport = "Patna Airport (85 km)" },
            new() { Name = "Rajgir", District = "Nalanda", StateId = S("IND", "Bihar"), Latitude = 25.0282, Longitude = 85.4212, NearestRailwayStation = "Rajgir Railway Station", NearestAirport = "Gaya Airport (75 km) / Patna Airport (100 km)" },
            new() { Name = "Pawapuri", District = "Nalanda", StateId = S("IND", "Bihar"), Latitude = 25.0950, Longitude = 85.5372, NearestRailwayStation = "Pawapuri Road / Bihar Sharif", NearestAirport = "Patna Airport (95 km)" },
            new() { Name = "Patna", District = "Patna", StateId = S("IND", "Bihar"), Latitude = 25.5941, Longitude = 85.1376, NearestRailwayStation = "Patna Junction", NearestAirport = "Jay Prakash Narayan International Airport, Patna" },
            new() { Name = "Maner", District = "Patna", StateId = S("IND", "Bihar"), Latitude = 25.6476, Longitude = 84.8806, NearestRailwayStation = "Bihta / Danapur Railway Station", NearestAirport = "Patna Airport (30 km)" },
            new() { Name = "Vaishali", District = "Vaishali", StateId = S("IND", "Bihar"), Latitude = 25.9861, Longitude = 85.1281, NearestRailwayStation = "Hajipur Junction (35 km)", NearestAirport = "Patna Airport (55 km)" },
            new() { Name = "Sasaram", District = "Rohtas", StateId = S("IND", "Bihar"), Latitude = 24.9503, Longitude = 84.0177, NearestRailwayStation = "Sasaram Junction", NearestAirport = "Gaya Airport (115 km)" },
            new() { Name = "Rohtas", District = "Rohtas", StateId = S("IND", "Bihar"), Latitude = 24.6442, Longitude = 83.9168, NearestRailwayStation = "Dehri-on-Sone / Sasaram", NearestAirport = "Varanasi / Gaya Airport" },
            new() { Name = "Valmiki Nagar", District = "West Champaran", StateId = S("IND", "Bihar"), Latitude = 27.4375, Longitude = 83.9114, NearestRailwayStation = "Valmikinagar Road / Bagaha", NearestAirport = "Gorakhpur / Patna Airport" },
            new() { Name = "Bettiah", District = "West Champaran", StateId = S("IND", "Bihar"), Latitude = 26.8027, Longitude = 84.5023, NearestRailwayStation = "Bettiah / Narkatiaganj Junction", NearestAirport = "Patna / Darbhanga Airport" },
            new() { Name = "Bhagalpur", District = "Bhagalpur", StateId = S("IND", "Bihar"), Latitude = 25.3478, Longitude = 87.2286, NearestRailwayStation = "Kahalgaon / Bhagalpur Junction", NearestAirport = "Deoghar / Patna Airport" },
            new() { Name = "Kesaria", District = "East Champaran", StateId = S("IND", "Bihar"), Latitude = 26.3340, Longitude = 84.8842, NearestRailwayStation = "Chakia / Motihari", NearestAirport = "Patna Airport (110 km)" },
            new() { Name = "Jehanabad", District = "Jehanabad", StateId = S("IND", "Bihar"), Latitude = 25.0056, Longitude = 85.0630, NearestRailwayStation = "Makhdumpur / Bela / Jehanabad", NearestAirport = "Gaya / Patna Airport" },
            new() { Name = "Nawada", District = "Nawada", StateId = S("IND", "Bihar"), Latitude = 24.7161, Longitude = 85.6238, NearestRailwayStation = "Nawada Railway Station", NearestAirport = "Gaya Airport (85 km)" },
            new() { Name = "Begusarai", District = "Begusarai", StateId = S("IND", "Bihar"), Latitude = 25.6256, Longitude = 86.1356, NearestRailwayStation = "Begusarai / Barauni Junction", NearestAirport = "Darbhanga / Patna Airport" },
            new() { Name = "Kaimur", District = "Kaimur (Bhabua)", StateId = S("IND", "Bihar"), Latitude = 25.0110, Longitude = 83.5750, NearestRailwayStation = "Bhabua Road Railway Station", NearestAirport = "Varanasi Airport (100 km)" },

            // Rest of India Cities
            new() { Name = "Agra", District = "Agra", StateId = S("IND", "Uttar Pradesh"), Latitude = 27.1751, Longitude = 78.0421 },
            new() { Name = "Varanasi", District = "Varanasi", StateId = S("IND", "Uttar Pradesh"), Latitude = 25.3176, Longitude = 82.9739 },
            new() { Name = "Ayodhya", District = "Ayodhya", StateId = S("IND", "Uttar Pradesh"), Latitude = 26.7922, Longitude = 82.1998 },
            new() { Name = "Mathura", District = "Mathura", StateId = S("IND", "Uttar Pradesh"), Latitude = 27.4924, Longitude = 77.6737 },
            new() { Name = "Vrindavan", District = "Mathura", StateId = S("IND", "Uttar Pradesh"), Latitude = 27.5806, Longitude = 77.7006 },
            new() { Name = "Prayagraj", District = "Prayagraj", StateId = S("IND", "Uttar Pradesh"), Latitude = 25.4358, Longitude = 81.8463 },
            new() { Name = "Sarnath", District = "Varanasi", StateId = S("IND", "Uttar Pradesh"), Latitude = 25.3811, Longitude = 83.0219 },

            new() { Name = "Nainital", District = "Nainital", StateId = S("IND", "Uttarakhand"), Latitude = 29.3919, Longitude = 79.4542 },
            new() { Name = "Mussoorie", District = "Dehradun", StateId = S("IND", "Uttarakhand"), Latitude = 30.4598, Longitude = 78.0644 },
            new() { Name = "Rishikesh", District = "Dehradun", StateId = S("IND", "Uttarakhand"), Latitude = 30.0869, Longitude = 78.2676 },
            new() { Name = "Haridwar", District = "Haridwar", StateId = S("IND", "Uttarakhand"), Latitude = 29.9457, Longitude = 78.1642 },
            new() { Name = "Kedarnath", District = "Rudraprayag", StateId = S("IND", "Uttarakhand"), Latitude = 30.7346, Longitude = 79.0669 },
            new() { Name = "Badrinath", District = "Chamoli", StateId = S("IND", "Uttarakhand"), Latitude = 30.7433, Longitude = 79.4938 },
            new() { Name = "Auli", District = "Chamoli", StateId = S("IND", "Uttarakhand"), Latitude = 30.5284, Longitude = 79.5698 },

            new() { Name = "Jaipur", District = "Jaipur", StateId = S("IND", "Rajasthan"), Latitude = 26.9124, Longitude = 75.7873 },
            new() { Name = "Udaipur", District = "Udaipur", StateId = S("IND", "Rajasthan"), Latitude = 24.5854, Longitude = 73.7125 },
            new() { Name = "Jaisalmer", District = "Jaisalmer", StateId = S("IND", "Rajasthan"), Latitude = 26.9157, Longitude = 70.9083 },
            new() { Name = "Jodhpur", District = "Jodhpur", StateId = S("IND", "Rajasthan"), Latitude = 26.2389, Longitude = 73.0243 },
            new() { Name = "Pushkar", District = "Ajmer", StateId = S("IND", "Rajasthan"), Latitude = 26.4897, Longitude = 74.5511 },

            new() { Name = "Manali", District = "Kullu", StateId = S("IND", "Himachal Pradesh"), Latitude = 32.2432, Longitude = 77.1892 },
            new() { Name = "Shimla", District = "Shimla", StateId = S("IND", "Himachal Pradesh"), Latitude = 31.1048, Longitude = 77.1734 },
            new() { Name = "Dharamshala", District = "Kangra", StateId = S("IND", "Himachal Pradesh"), Latitude = 32.2190, Longitude = 76.3234 },
            new() { Name = "Dalhousie", District = "Chamba", StateId = S("IND", "Himachal Pradesh"), Latitude = 32.5387, Longitude = 75.9710 },

            new() { Name = "Srinagar", District = "Srinagar", StateId = S("IND", "Jammu and Kashmir"), Latitude = 34.0837, Longitude = 74.7973 },
            new() { Name = "Gulmarg", District = "Baramulla", StateId = S("IND", "Jammu and Kashmir"), Latitude = 34.0484, Longitude = 74.3805 },
            new() { Name = "Pahalgam", District = "Anantnag", StateId = S("IND", "Jammu and Kashmir"), Latitude = 34.0161, Longitude = 75.3150 },
            new() { Name = "Sonamarg", District = "Ganderbal", StateId = S("IND", "Jammu and Kashmir"), Latitude = 34.2996, Longitude = 75.2930 },

            new() { Name = "Calangute", District = "North Goa", StateId = S("IND", "Goa"), Latitude = 15.5439, Longitude = 73.7553 },
            new() { Name = "Mollem", District = "South Goa", StateId = S("IND", "Goa"), Latitude = 15.3144, Longitude = 74.3143 },

            new() { Name = "Munnar", District = "Idukki", StateId = S("IND", "Kerala"), Latitude = 10.0889, Longitude = 77.0595 },
            new() { Name = "Alleppey", District = "Alappuzha", StateId = S("IND", "Kerala"), Latitude = 9.4981, Longitude = 76.3388 },
            new() { Name = "Kochi", District = "Ernakulam", StateId = S("IND", "Kerala"), Latitude = 9.9312, Longitude = 76.2673 },
            new() { Name = "Wayanad", District = "Wayanad", StateId = S("IND", "Kerala"), Latitude = 11.6854, Longitude = 76.1320 },

            new() { Name = "Leh", District = "Leh", StateId = S("IND", "Ladakh"), Latitude = 34.1526, Longitude = 77.5771 },
            new() { Name = "Darjeeling", District = "Darjeeling", StateId = S("IND", "West Bengal"), Latitude = 27.0410, Longitude = 88.2663 },
            new() { Name = "Shillong", District = "East Khasi Hills", StateId = S("IND", "Meghalaya"), Latitude = 25.5788, Longitude = 91.8933 },
            new() { Name = "Gangtok", District = "East Sikkim", StateId = S("IND", "Sikkim"), Latitude = 27.3314, Longitude = 88.6138 },
            new() { Name = "Port Blair", District = "South Andaman", StateId = S("IND", "Andaman and Nicobar Islands"), Latitude = 11.6234, Longitude = 92.7265 },
            new() { Name = "Madurai", District = "Madurai", StateId = S("IND", "Tamil Nadu"), Latitude = 9.9252, Longitude = 78.1198 },
            new() { Name = "Hampi", District = "Vijayanagara", StateId = S("IND", "Karnataka"), Latitude = 15.3350, Longitude = 76.4600 },
            new() { Name = "Mumbai", District = "Mumbai", StateId = S("IND", "Maharashtra"), Latitude = 19.0760, Longitude = 72.8777 },
            new() { Name = "Bhuj", District = "Kutch", StateId = S("IND", "Gujarat"), Latitude = 23.7337, Longitude = 69.8597 },
            new() { Name = "Puri", District = "Puri", StateId = S("IND", "Odisha"), Latitude = 19.8135, Longitude = 85.8312 },

            // International Cities
            new() { Name = "Tokyo", StateId = S("JPN", "Kanto & Chubu"), Latitude = 35.6762, Longitude = 139.6503 },
            new() { Name = "Kyoto", StateId = S("JPN", "Kansai"), Latitude = 35.0116, Longitude = 135.7681 },
            new() { Name = "Fujinomiya", StateId = S("JPN", "Kanto & Chubu"), Latitude = 35.3606, Longitude = 138.7274 },
            new() { Name = "Bangkok", StateId = S("THA", "Central & Southern Thailand"), Latitude = 13.7563, Longitude = 100.5018 },
            new() { Name = "Phuket", StateId = S("THA", "Central & Southern Thailand"), Latitude = 7.8804, Longitude = 98.3923 },
            new() { Name = "Krabi", StateId = S("THA", "Central & Southern Thailand"), Latitude = 8.0863, Longitude = 98.9063 },
            new() { Name = "Singapore", StateId = S("SGP", "Singapore Central"), Latitude = 1.3521, Longitude = 103.8198 },
            new() { Name = "Ubud", StateId = S("IDN", "Bali Province"), Latitude = -8.5069, Longitude = 115.2625 },
            new() { Name = "Kuala Lumpur", StateId = S("MYS", "Federal Territory"), Latitude = 3.1390, Longitude = 101.6869 },
            new() { Name = "Dubai", StateId = S("ARE", "Dubai & Abu Dhabi Emirates"), Latitude = 25.2048, Longitude = 55.2708 },
            new() { Name = "Abu Dhabi", StateId = S("ARE", "Dubai & Abu Dhabi Emirates"), Latitude = 24.4539, Longitude = 54.3773 },
            new() { Name = "Kathmandu", StateId = S("NPL", "Bagmati & Gandaki"), Latitude = 27.7172, Longitude = 85.3240 },
            new() { Name = "Pokhara", StateId = S("NPL", "Bagmati & Gandaki"), Latitude = 28.2096, Longitude = 83.9856 },
            new() { Name = "Malé", StateId = S("MDV", "Kaafu Atoll"), Latitude = 4.1755, Longitude = 73.5093 },
            new() { Name = "Paris", StateId = S("FRA", "Île-de-France"), Latitude = 48.8566, Longitude = 2.3522 },
            new() { Name = "Interlaken", StateId = S("CHE", "Bernese Oberland & Zurich"), Latitude = 46.6863, Longitude = 7.8632 },
            new() { Name = "Zurich", StateId = S("CHE", "Bernese Oberland & Zurich"), Latitude = 47.3769, Longitude = 8.5417 },
            new() { Name = "Rome", StateId = S("ITA", "Lazio & Veneto"), Latitude = 41.9028, Longitude = 12.4964 },
            new() { Name = "Venice", StateId = S("ITA", "Lazio & Veneto"), Latitude = 45.4408, Longitude = 12.3155 },
            new() { Name = "London", StateId = S("GBR", "Greater London"), Latitude = 51.5072, Longitude = -0.1276 },
            new() { Name = "Berlin", StateId = S("DEU", "Berlin State"), Latitude = 52.5200, Longitude = 13.4050 },
            new() { Name = "Barcelona", StateId = S("ESP", "Catalonia"), Latitude = 41.3874, Longitude = 2.1686 },
            new() { Name = "Santorini", StateId = S("GRC", "South Aegean"), Latitude = 36.3932, Longitude = 25.4615 },
            new() { Name = "Amsterdam", StateId = S("NLD", "North Holland"), Latitude = 52.3676, Longitude = 4.9041 },
            new() { Name = "New York", StateId = S("USA", "New York, Arizona & Nevada"), Latitude = 40.7128, Longitude = -74.0060 },
            new() { Name = "Grand Canyon Village", StateId = S("USA", "New York, Arizona & Nevada"), Latitude = 36.1069, Longitude = -112.1129 },
            new() { Name = "Las Vegas", StateId = S("USA", "New York, Arizona & Nevada"), Latitude = 36.1699, Longitude = -115.1398 },
            new() { Name = "Toronto", StateId = S("CAN", "Ontario & British Columbia"), Latitude = 43.6532, Longitude = -79.3832 },
            new() { Name = "Vancouver", StateId = S("CAN", "Ontario & British Columbia"), Latitude = 49.2827, Longitude = -123.1207 },
            new() { Name = "Cancun", StateId = S("MEX", "Quintana Roo"), Latitude = 21.1619, Longitude = -86.8515 },
            new() { Name = "Rio de Janeiro", StateId = S("BRA", "Rio de Janeiro State"), Latitude = -22.9068, Longitude = -43.1729 },
            new() { Name = "Buenos Aires", StateId = S("ARG", "Buenos Aires City"), Latitude = -34.6037, Longitude = -58.3816 },
            new() { Name = "Machu Picchu", StateId = S("PER", "Cusco Region"), Latitude = -13.1631, Longitude = -72.5450 },
            new() { Name = "Giza", StateId = S("EGY", "Giza Governorate"), Latitude = 29.9792, Longitude = 31.1342 },
            new() { Name = "Cape Town", StateId = S("ZAF", "Western Cape"), Latitude = -33.9249, Longitude = 18.4241 },
            new() { Name = "Maasai Mara", StateId = S("KEN", "Narok County"), Latitude = -1.4061, Longitude = 35.0168 },
            new() { Name = "Marrakech", StateId = S("MAR", "Marrakech-Safi"), Latitude = 31.6295, Longitude = -7.9811 },
            new() { Name = "Sydney", StateId = S("AUS", "New South Wales & Victoria"), Latitude = -33.8688, Longitude = 151.2093 },
            new() { Name = "Melbourne", StateId = S("AUS", "New South Wales & Victoria"), Latitude = -37.8136, Longitude = 144.9631 },
            new() { Name = "Queenstown", StateId = S("NZL", "Otago"), Latitude = -45.0312, Longitude = 168.6626 }
        };
        return list;
    }

    private static List<Category> GetCategories() =>
    [
        new() { Name = "Buddhist Tourism", Slug = "buddhist-tourism", IconClass = "bi-brightness-high", BannerColor = "#F59E0B", IsBiharCategory = true, DisplayOrder = 1, Description = "Sacred sites of Gautama Buddha's enlightenment, teachings, stupas, and monastic heritage." },
        new() { Name = "Hindu Religious Tourism", Slug = "hindu-religious-tourism", IconClass = "bi-bank", BannerColor = "#EA580C", IsBiharCategory = true, DisplayOrder = 2, Description = "Revered temples, sacred rivers, jyotirlingas, and pilgrimage corridors." },
        new() { Name = "Jain Tourism", Slug = "jain-tourism", IconClass = "bi-gem", BannerColor = "#10B981", IsBiharCategory = true, DisplayOrder = 3, Description = "Ancient Tirthankara pilgrimage sites including Pawapuri and Vaishali." },
        new() { Name = "Historical Places", Slug = "historical-places", IconClass = "bi-hourglass-split", BannerColor = "#2563EB", IsBiharCategory = true, DisplayOrder = 4, Description = "UNESCO ruins, ancient universities, archaeological wonders, and timeless heritage." },
        new() { Name = "Forts and Monuments", Slug = "forts-and-monuments", IconClass = "bi-shield-shaded", BannerColor = "#4F46E5", IsBiharCategory = true, DisplayOrder = 5, Description = "Hilltop citadels, imperial tombs, royal palaces, and architectural marvels." },
        new() { Name = "Waterfalls", Slug = "waterfalls", IconClass = "bi-droplet-half", BannerColor = "#06B6D4", IsBiharCategory = true, DisplayOrder = 6, Description = "Cascading mountain falls, plateau springs, and scenic monsoon trails." },
        new() { Name = "Wildlife and Nature", Slug = "wildlife-and-nature", IconClass = "bi-tree", BannerColor = "#059669", IsBiharCategory = true, DisplayOrder = 7, Description = "Tiger reserves, wetlands, bird sanctuaries, and lush national parks." },
        new() { Name = "Museums", Slug = "museums", IconClass = "bi-building-columns", BannerColor = "#7C3AED", IsBiharCategory = true, DisplayOrder = 8, Description = "World-class art galleries, archaeological collections, and cultural archives." },
        new() { Name = "Adventure Tourism", Slug = "adventure-tourism", IconClass = "bi-compass", BannerColor = "#0EA5E9", IsBiharCategory = true, DisplayOrder = 9, Description = "Glass skywalks, ropeways, skiing slopes, trekking routes, and canyon trails." },
        new() { Name = "Beaches & Islands", Slug = "beaches-islands", IconClass = "bi-umbrella", BannerColor = "#14B8A6", IsBiharCategory = false, DisplayOrder = 10, Description = "Sun-kissed coastlines, turquoise lagoons, coral atolls, and island escapes." },
        new() { Name = "Hill Stations & Mountains", Slug = "hill-stations-mountains", IconClass = "bi-snow2", BannerColor = "#0284C7", IsBiharCategory = false, DisplayOrder = 11, Description = "Misty tea estates, snow-clad Himalayan peaks, and Alpine valleys." },
        new() { Name = "Modern Cities & Skylines", Slug = "modern-cities", IconClass = "bi-buildings", BannerColor = "#1D4ED8", IsBiharCategory = false, DisplayOrder = 12, Description = "Cosmopolitan capitals, futuristic waterfronts, and cultural boulevards." },
        new() { Name = "Sikh & Islamic Heritage", Slug = "sikh-islamic-heritage", IconClass = "bi-star", BannerColor = "#0D9488", IsBiharCategory = false, DisplayOrder = 13, Description = "Sacred Takhts, Sufi shrines, and historic Indo-Islamic monuments." }
    ];
}
