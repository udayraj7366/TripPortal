using TripPortal.Models;

namespace TripPortal.Data;

public static partial class DbSeeder
{
    private static List<TouristPlace> BuildInternationalDestinations(
        Dictionary<string, int> countryMap,
        Dictionary<string, int> stateMap,
        Dictionary<string, int> cityMap,
        Dictionary<string, int> catMap)
    {
        TouristPlace WorldPlace(
            string name, string slug, string iso, string stateName, string cityName, string catSlug,
            double lat, double lng, string img, string tagline, string shortDesc, string fullDesc,
            string history, string attractions, string bestTime, string currencyCode, string currencyInfo,
            string food, string transport, string tips, string safety, decimal? minB, decimal? maxB, string tier,
            bool featured = false, bool popular = true, bool trending = false)
        {
            int cid = countryMap[iso];
            int sid = stateMap[$"{cid}:{stateName}"];
            int cityId = cityMap[$"{sid}:{cityName}"];
            return new TouristPlace
            {
                Name = name,
                Slug = slug,
                Tagline = tagline,
                ShortDescription = shortDesc,
                FullDescription = fullDesc,
                HistoryAndCulture = history,
                FamousAttractions = attractions,
                BestTimeToVisit = bestTime,
                AverageWeather = "Temperate or regional seasonal climate; check local weather before departure.",
                CurrencyInfo = currencyInfo,
                LocalFood = food,
                LocalTransportation = transport,
                TravelTips = tips,
                SafetyInformation = safety,
                EstimatedBudgetMin = minB,
                EstimatedBudgetMax = maxB,
                BudgetTier = tier,
                CurrencyCode = currencyCode,
                Latitude = lat,
                Longitude = lng,
                MainImageUrl = img,
                IsFeatured = featured,
                IsPopular = popular,
                IsTrending = trending,
                IsBiharSpecial = false,
                PopularityScore = featured ? 95 : 83,
                CountryId = cid,
                StateId = sid,
                CityId = cityId,
                CategoryId = catMap[catSlug]
            };
        }

        return
        [
            // ASIA
            WorldPlace("Tokyo – Shibuya & Senso-ji", "tokyo-japan", "JPN", "Kanto & Chubu", "Tokyo", "modern-cities",
                35.6762, 139.6503, "/images/destinations/world-japan.svg",
                "Neon-lit metropolis meeting centuries-old Edo shrines",
                "World capital of precision transit, Asakusa Senso-ji Temple, Shibuya Crossing, and Tsukiji culinary markets.",
                "Tokyo dazzles visitors with effortless contrast—from serene Meiji Jingu forest shrines and historic Asakusa to gleaming Tokyo Skytree skylines and vibrant Shibuya.",
                "Originated as Edo, seat of the Tokugawa Shogunate before becoming Japan's imperial capital in 1868.",
                "Senso-ji Temple, Shibuya Crossing, Meiji Jingu Shrine, Tokyo Skytree, Shinjuku Gyoen",
                "March – May (Cherry Blossoms) & October – November", "JPY", "JPY (¥) – Japanese Yen",
                "Sushi, Ramen, Tempura, Matcha sweets", "World-class JR lines, Tokyo Metro, Suica/PASMO IC cards.",
                "Reserve Shinkansen seats early during Sakura season and carry some Yen cash for small ramen shops.",
                "Consistently ranked among the safest major cities worldwide.", 12000, 35000, "Moderate", featured: true, trending: true),
            WorldPlace("Kyoto Cultural Heritage", "kyoto-japan", "JPN", "Kansai", "Kyoto", "historical-places",
                35.0116, 135.7681, "/images/destinations/world-japan.svg",
                "Imperial capital of 1,600 temples, Zen gardens & bamboo groves",
                "Iconic Fushimi Inari torii gates, Arashiyama Bamboo Grove, Kinkaku-ji Golden Pavilion, and Gion.",
                "Kyoto preserves Japan's classical soul across UNESCO shrines, wooden machiya townhouses, tea ceremonies, and seasonal autumn maple gardens.",
                "Imperial capital of Japan for over a millennium (794–1868 CE).",
                "Fushimi Inari Taisha, Kinkaku-ji, Kiyomizu-dera, Arashiyama Bamboo Grove, Gion District",
                "March – May & October – November", "JPY", "JPY (¥) – Japanese Yen",
                "Kaiseki cuisine, Matcha Uji parfaits, Yuba", "Extensive city buses, Keihan/Hankyu rail, and scenic walking paths.",
                "Arrive at Fushimi Inari and Arashiyama before 7:30 AM for peaceful photos.",
                "Respect photography bans on private Gion streets.", 11000, 30000, "Moderate", featured: true),
            WorldPlace("Mount Fuji", "mount-fuji-japan", "JPN", "Kanto & Chubu", "Fujinomiya", "hill-stations-mountains",
                35.3606, 138.7274, "/images/destinations/world-japan.svg",
                "Japan's sacred snow-capped volcanic stratovolcano & UNESCO icon",
                "Symmetrical 3,776-meter peak framed by Fuji Five Lakes, Chureito Pagoda, and scenic hot springs.",
                "Revered in Japanese art and poetry for centuries, Mount Fuji inspires travelers year-round from Lake Kawaguchiko viewpoints and summer climbing trails.",
                "Sacred cultural icon immortalized in Hokusai's woodblock prints; UNESCO World Heritage Site.",
                "Lake Kawaguchiko, Chureito Pagoda, Fuji Subaru Line 5th Station, Oshino Hakkai",
                "December – February (clear views) & July – early Sept (summit climbing)", "JPY", "JPY (¥) – Japanese Yen",
                "Hoto noodles, Fujiyama matcha treats", "JR Fuji Excursion express trains and highway buses from Shinjuku.",
                "Morning hours offer the clearest cloud-free views of the peak.",
                "Summer summit climbs require proper alpine layers and trail registration.", 8000, 22000, "Moderate"),
            WorldPlace("Bangkok – Temples & Chao Phraya", "bangkok-thailand", "THA", "Central & Southern Thailand", "Bangkok", "modern-cities",
                13.7563, 100.5018, "/images/destinations/india-palace.svg",
                "Gilded royal palaces, floating markets & vibrant street life",
                "Home to the Grand Palace, Wat Arun, Wat Pho Reclining Buddha, and lively Chao Phraya river ferries.",
                "Thailand's capital combines ornate gilded wats and tranquil canal communities with rooftop dining and bustling night markets.",
                "Founded in 1782 as the Rattanakosin royal capital along the Chao Phraya River.",
                "Grand Palace & Wat Phra Kaew, Wat Arun, Wat Pho, Chatuchak Market",
                "November to February", "THB", "THB (฿) – Thai Baht",
                "Pad Thai, Tom Yum Goong, Mango Sticky Rice", "BTS Skytrain, MRT Metro, and Chao Phraya express boats.",
                "Dress modestly (covered shoulders and knees) when entering royal temple grounds.",
                "Use metered taxis or verified ride-hailing apps.", 4500, 14000, "Budget"),
            WorldPlace("Phuket & Krabi Andaman Coast", "phuket-krabi-thailand", "THA", "Central & Southern Thailand", "Phuket", "beaches-islands",
                7.8804, 98.3923, "/images/destinations/india-beach.svg",
                "Emerald Andaman waters & dramatic limestone karsts",
                "Tropical beaches, Railay cliffs, Phi Phi archipelago cruises, and vibrant Old Phuket Town.",
                "Southern Thailand's Andaman coast offers dramatic sea cliffs, snorkeling reefs, and island-hopping between Phuket, Krabi, and Phang Nga Bay.",
                "Historic tin-mining and maritime trading ports along the Andaman Sea.",
                "Patong & Kata Beaches, Phang Nga Bay, Railay Beach (Krabi), Big Buddha Phuket",
                "November to April", "THB", "THB (฿) – Thai Baht",
                "Southern Thai Curries, Fresh Grilled Seafood, Roti", "Airport shuttles, songthaews, and licensed longtail/speedboat tours.",
                "Book certified boat tours and check sea-weather flags before island excursions.",
                "Follow reef-safe sunscreen practices and swim inside designated buoys.", 5500, 18000, "Moderate", trending: true),
            WorldPlace("Marina Bay Sands & Sentosa", "singapore", "SGP", "Singapore Central", "Singapore", "modern-cities",
                1.2834, 103.8607, "/images/destinations/world-city.svg",
                "Futuristic Garden City waterfront & island resort playground",
                "Iconic Marina Bay skyline, Supertree Grove at Gardens by the Bay, Jewel Changi, and Sentosa beaches.",
                "Singapore pairs spotless transit and lush urban biophilia with hawker heritage, Merlion Park, and Sentosa's family-friendly attractions.",
                "Transformed from a maritime entrepôt into a global sustainability and architecture showcase.",
                "Marina Bay Sands SkyPark, Gardens by the Bay, Sentosa Island, Merlion Park, Jewel Changi",
                "February to April (pleasant year-round)", "SGD", "SGD ($) – Singapore Dollar",
                "Hainanese Chicken Rice, Laksa, Chili Crab, Kaya Toast", "Seamless MRT rail network and cashless tap-to-pay buses.",
                "Sample Michelin-recognized street dishes affordably at Maxwell or Lau Pa Sat hawker centers.",
                "Strictly follow cleanliness and local civic regulations.", 10000, 32000, "Luxury", featured: true),
            WorldPlace("Bali – Ubud & Uluwatu", "bali-indonesia", "IDN", "Bali Province", "Ubud", "beaches-islands",
                -8.5069, 115.2625, "/images/destinations/world-coastal.svg",
                "Island of the Gods – terraced rice paddies, sea temples & surf cliffs",
                "Emerald Tegallalang terraces, Ubud Sacred Monkey Forest, cliffside Uluwatu Temple, and coastal sunsets.",
                "Bali blends Hindu-Balinese temple ceremonies, lush volcanic highlands, world-class wellness retreats, and dramatic Indian Ocean cliffs.",
                "Unique Hindu-Balinese Subak irrigation culture recognized by UNESCO.",
                "Tegallalang Rice Terraces, Uluwatu Temple, Tanah Lot, Ubud Palace, Mount Batur",
                "May to September", "IDR", "IDR (Rp) – Indonesian Rupiah",
                "Nasi Goreng, Babi Guling / Ayam Betutu, Balinese Kopi", "Private day-hire drivers, metered taxis, and airport transfers.",
                "Wear a sarong at temple entrances and allow extra buffer time for Bali road traffic.",
                "Watch belongings near Ubud monkeys and respect sea currents.", 6000, 20000, "Moderate", trending: true),
            WorldPlace("Kuala Lumpur – Petronas Skyline", "kuala-lumpur-malaysia", "MYS", "Federal Territory", "Kuala Lumpur", "modern-cities",
                3.1579, 101.7116, "/images/destinations/world-city.svg",
                "Iconic Twin Towers, limestone Batu Caves & multicultural cuisine",
                "Soaring Petronas Twin Towers skybridge, rainbow steps of Batu Caves, and vibrant Jalan Alor street food.",
                "Malaysia's capital showcases gleaming modern towers beside colonial Moorish-style Sultan Abdul Samad heritage and diverse Malay, Chinese, and Indian culinary quarters.",
                "Grew from a 19th-century river confluence mining town into Southeast Asia's modern skyline hub.",
                "Petronas Twin Towers, KLCC Park, Batu Caves, Merdeka Square, Bukit Bintang",
                "December – February & June – August", "MYR", "MYR (RM) – Malaysian Ringgit",
                "Nasi Lemak, Roti Canai, Char Kway Teow, Teh Tarik", "KLIA Ekspres airport rail, LRT, MRT, and Monorail.",
                "Book Petronas Skybridge observation tickets online days ahead.",
                "Stay hydrated in humid tropical afternoons.", 5000, 15000, "Moderate"),
            WorldPlace("Dubai – Burj Khalifa & Marina", "dubai-uae", "ARE", "Dubai & Abu Dhabi Emirates", "Dubai", "modern-cities",
                25.1972, 55.2744, "/images/destinations/world-desert.svg",
                "Record-shattering desert skyline, gold souks & Arabian dunes",
                "World's tallest Burj Khalifa, Dubai Fountain, Palm Jumeirah, historic Al Fahidi district, and desert safaris.",
                "Rising beside the Arabian Gulf, Dubai unites ultra-modern architecture and family theme parks with traditional abra creek crossings and golden desert dunes.",
                "Evolved from a historic pearl-diving port on Dubai Creek into a global aviation and tourism hub.",
                "Burj Khalifa At The Top, Dubai Mall & Fountain, Museum of the Future, Al Fahidi, Desert Safari",
                "November to March", "AED", "AED – UAE Dirham",
                "Shawarma, Luqaimat, Machboos, Arabic Kunafa", "Driverless Dubai Metro, Nol smart cards, trams, and RTA taxis.",
                "Book Burj Khalifa and Museum of the Future timed tickets well in advance.",
                "Dress respectfully in public malls and heritage quarters.", 12000, 40000, "Luxury", featured: true),
            WorldPlace("Abu Dhabi – Sheikh Zayed Grand Mosque", "abu-dhabi-uae", "ARE", "Dubai & Abu Dhabi Emirates", "Abu Dhabi", "forts-and-monuments",
                24.4128, 54.4750, "/images/destinations/world-desert.svg",
                "Luminous marble domes, Louvre Abu Dhabi & Yas Island",
                "Architectural splendor of Sheikh Zayed Grand Mosque paired with world-class museums on Saadiyat Island.",
                "The UAE's capital offers tranquil waterfront corniche promenades, magnificent white marble domes reflected in serene pools, and Jean Nouvel's Louvre Abu Dhabi.",
                "Capital of the United Arab Emirates blending Bedouin heritage with global cultural landmarks.",
                "Sheikh Zayed Grand Mosque, Louvre Abu Dhabi, Qasr Al Watan, Corniche Beach",
                "November to March", "AED", "AED – UAE Dirham",
                "Emirati Harees, Dates & Arabic Coffee, Levant grills", "Modern city taxis and intercity buses from Dubai (~90 mins).",
                "Register online for free Grand Mosque visitor passes and observe modest dress rules.",
                "Carry sunglasses for bright white marble courtyards.", 10000, 32000, "Luxury"),
            WorldPlace("Kathmandu & Pokhara", "kathmandu-pokhara-nepal", "NPL", "Bagmati & Gandaki", "Kathmandu", "hill-stations-mountains",
                27.7172, 85.3240, "/images/destinations/india-himalayas.svg",
                "UNESCO Himalayan temples & serene Annapurna lakeside vistas",
                "Pashupatinath, Boudhanath Stupa, and Durbar Squares paired with Pokhara's Phewa Lake and Sarangkot sunrise.",
                "Nepal enchants Indian and global travelers alike with Kathmandu Valley's brick-and-wood pagodas and Pokhara's glassy lake reflecting Machapuchare and the Annapurna massif.",
                "Centuries-old Himalayan cultural crossroads of Hindu and Buddhist traditions.",
                "Boudhanath Stupa, Pashupatinath Temple, Swayambhunath, Phewa Lake & Sarangkot (Pokhara)",
                "October – December & March – April", "NPR", "NPR – Nepalese Rupee (INR widely accepted at border/select zones)",
                "Dal Bhat Tarkari, Newari Yomari, Momos, Thakali Thali", "Short domestic flights or scenic Prithvi Highway buses between Kathmandu and Pokhara.",
                "Indian citizens can travel with valid Passport or Voter ID per current bilateral norms—verify travel docs before departure.",
                "Carry layers for cool mornings at Sarangkot.", 3000, 9000, "Budget"),
            WorldPlace("Malé & Coral Atolls", "male-maldives", "MDV", "Kaafu Atoll", "Malé", "beaches-islands",
                4.1755, 73.5093, "/images/destinations/india-beach.svg",
                "Crystal-clear Indian Ocean turquoise lagoons & coral reefs",
                "Sun-drenched coral islands featuring snorkeling reefs, overwater villas, and vibrant Malé fish markets.",
                "Spanning 26 ring-shaped coral atolls across the equator, the Maldives offers unmatched marine clarity, manta ray snorkeling, and tranquil island stays.",
                "Historic Indian Ocean maritime crossroads with unique Dhivehi island heritage.",
                "Kaafu Atoll Reefs, Malé Hukuru Miskiy, Hulhumalé Beach, Bioluminescent Shores",
                "November to April", "MVR", "MVR / USD widely used in resorts",
                "Mas Huni, Garudhiya fish broth, fresh tropical fruit", "Speedboats and seaplanes from Velana International Airport.",
                "Explore local inhabited islands like Maafushi for budget-friendly stays alongside luxury resorts.",
                "Respect local island dress codes outside resort islands.", 15000, 55000, "Luxury"),

            // EUROPE
            WorldPlace("Paris – Eiffel Tower & Louvre", "paris-france", "FRA", "Île-de-France", "Paris", "modern-cities",
                48.8584, 2.2945, "/images/destinations/world-paris.svg",
                "City of Light – iron lattice icon, Louvre art & Seine boulevards",
                "Global capital of art, fashion, and architecture featuring the Eiffel Tower, Louvre Museum, and Montmartre.",
                "Straddling the Seine River, Paris charms every generation with Haussmannian avenues, Notre-Dame Cathedral, Musée d'Orsay impressionists, and cozy corner boulangeries.",
                "From Roman Lutetia to Enlightenment capital and host of the 1889 Exposition Universelle.",
                "Eiffel Tower, Louvre Museum, Seine River Cruise, Montmartre & Sacré-Cœur, Arc de Triomphe",
                "April – June & September – October", "EUR", "EUR (€) – Euro",
                "Croissants, Crêpes, French Onion Soup, Macarons", "Paris Métro, RER trains, and scenic riverside walking paths.",
                "Book Louvre and Eiffel Tower timed entry tickets weeks in advance.",
                "Stay alert against pickpockets in crowded Metro stations and tourist plazas.", 18000, 50000, "Luxury", featured: true, trending: true),
            WorldPlace("Interlaken & Zurich", "interlaken-zurich-switzerland", "CHE", "Bernese Oberland & Zurich", "Interlaken", "hill-stations-mountains",
                46.6863, 7.8632, "/images/destinations/world-swiss.svg",
                "Emerald alpine lakes beneath Jungfrau peaks & scenic Swiss rail",
                "Bernese Oberland adventure hub nestled between Lakes Thun and Brienz paired with Zurich's historic Old Town.",
                "Switzerland delivers postcard alpine perfection—turquoise glacial lakes, cogwheel trains ascending Jungfraujoch, Harder Kulm viewpoints, and Zurich's spotless lakeside promenades.",
                "Centuries of Swiss confederation history and pioneering mountain railway engineering.",
                "Jungfraujoch Top of Europe, Harder Kulm, Lake Brienz Cruise, Zurich Bahnhofstrasse & Old Town",
                "June – September & December – March", "CHF", "CHF – Swiss Franc",
                "Swiss Cheese Fondue, Rösti, Artisan Swiss Chocolate", "Swiss Federal Railways (SBB) and Swiss Travel Pass.",
                "Evaluate a Swiss Travel Pass or Half Fare Card to save significantly on mountain excursions.",
                "Check mountain webcams before ascending Jungfraujoch for clear visibility.", 22000, 60000, "Luxury", featured: true),
            WorldPlace("Rome & Venice", "rome-venice-italy", "ITA", "Lazio & Veneto", "Rome", "historical-places",
                41.8902, 12.4922, "/images/destinations/world-paris.svg",
                "Eternal Colosseum monuments & romantic Venetian lagoon canals",
                "Ancient Roman Forum and Colosseum paired with Venice's Grand Canal, Rialto Bridge, and St. Mark's Basilica.",
                "Italy weaves millennia of classical antiquity, Renaissance art, and lagoon engineering into one unforgettable Mediterranean journey.",
                "Cradle of the Roman Empire, Renaissance humanism, and the Maritime Republic of Venice.",
                "Colosseum & Roman Forum, Trevi Fountain, Pantheon, Venice Grand Canal & St. Mark's Square",
                "April – June & September – October", "EUR", "EUR (€) – Euro",
                "Neapolitan Pizza, Carbonara, Gelato, Tiramisu", "High-speed Frecciarossa trains connect Rome and Venice in ~4 hours; Vaporetto waterbuses in Venice.",
                "Reserve Colosseum Underground/Arena tickets directly via official portals early.",
                "Validate regional rail/waterbus tickets before boarding to avoid fines.", 16000, 45000, "Moderate", featured: true),
            WorldPlace("London – Royal Heritage & Thames", "london-uk", "GBR", "Greater London", "London", "modern-cities",
                51.5072, -0.1276, "/images/destinations/world-city.svg",
                "Historic Westminster, Tower of London & world-class free museums",
                "Big Ben, Buckingham Palace, Tower Bridge, British Museum, and vibrant West End theaters.",
                "Spanning two millennia along the River Thames, London fuses royal pageantry and historic pubs with dynamic neighborhoods like Soho, Camden, and South Bank.",
                "Founded as Roman Londinium; evolved into a global cultural and financial capital.",
                "Big Ben & Westminster, Tower of London, Tower Bridge, British Museum, Buckingham Palace",
                "May to September", "GBP", "GBP (£) – Pound Sterling",
                "Fish & Chips, Sunday Roast, Borough Market street eats, Afternoon Tea", "London Underground (Tube) & red buses with contactless/Oyster cards.",
                "Most major national museums including the British Museum and National Gallery offer free general entry.",
                "Carry a compact umbrella year-round and look both ways when crossing streets.", 18000, 48000, "Luxury"),
            WorldPlace("Berlin – History & Museum Island", "berlin-germany", "DEU", "Berlin State", "Berlin", "historical-places",
                52.5163, 13.3777, "/images/destinations/world-city.svg",
                "Brandenburg Gate, UNESCO Museum Island & creative urban energy",
                "Monumental modern European history spanning the Berlin Wall Memorial, Reichstag Dome, and green Tiergarten.",
                "Berlin stands as a living chronicle of modern history alongside cutting-edge galleries, riverside parks, and diverse neighborhoods.",
                "Reunified German capital preserving key 20th-century landmarks and Prussian heritage.",
                "Brandenburg Gate, Reichstag Glass Dome, Museum Island, East Side Gallery",
                "May to September", "EUR", "EUR (€) – Euro",
                "Currywurst, Döner Kebab, Pretzels, Berliner pastries", "U-Bahn, S-Bahn, and tram networks.",
                "Register online in advance for free entry to the Reichstag Glass Dome.",
                "Bike lanes run alongside sidewalks—avoid walking in cycling paths.", 14000, 36000, "Moderate"),
            WorldPlace("Barcelona – Gaudí & Mediterranean", "barcelona-spain", "ESP", "Catalonia", "Barcelona", "modern-cities",
                41.4036, 2.1744, "/images/destinations/world-coastal.svg",
                "Soaring Sagrada Família spires, Park Güell & Gothic Quarter",
                "Catalan modernist masterpieces by Antoni Gaudí meeting Mediterranean beaches and lively La Boqueria market.",
                "Barcelona pairs whimsical stone architecture and medieval alleys with golden Barceloneta sands and sunlit tapas plazas.",
                "Catalan Mediterranean port transformed by 19th-century Modernisme architecture.",
                "La Sagrada Família, Park Güell, Casa Batlló, Gothic Quarter, Barceloneta Beach",
                "April – June & September – October", "EUR", "EUR (€) – Euro",
                "Paella, Tapas, Patatas Bravas, Churros con Chocolate", "Barcelona Metro and T-Casual multi-ride transit cards.",
                "Book Sagrada Família and Park Güell entry weeks in advance—walk-up tickets often sell out.",
                "Keep bags zipped along crowded Las Ramblas.", 15000, 40000, "Moderate"),
            WorldPlace("Santorini – Caldera & Oia", "santorini-greece", "GRC", "South Aegean", "Santorini", "beaches-islands",
                36.3932, 25.4615, "/images/destinations/world-coastal.svg",
                "Whitewashed cliffside villages & blue-domed Aegean sunsets",
                "Volcanic Cycladic island renowned for Oia sunsets, Fira cliff walks, and red-and-black sand beaches.",
                "Formed by one of history's largest volcanic eruptions, Santorini's crescent cliffs gleam with whitewashed architecture overlooking deep indigo Aegean waters.",
                "Ancient Minoan Akrotiri civilization and iconic Cycladic maritime villages.",
                "Oia Sunset Viewpoints, Fira-to-Oia Cliff Trail, Akrotiri Excavations, Red Beach",
                "May to October", "EUR", "EUR (€) – Euro",
                "Greek Salad, Moussaka, Grilled Octopus, Baklava", "Local KTEL buses, taxis, and Aegean ferries/domestic flights.",
                "Walk the scenic Fira-to-Oia caldera path early morning before midday heat.",
                "Reserve cliffside sunset dining tables well ahead in peak summer.", 17000, 50000, "Luxury", trending: true),
            WorldPlace("Amsterdam – Canals & Museums", "amsterdam-netherlands", "NLD", "North Holland", "Amsterdam", "modern-cities",
                52.3676, 4.9041, "/images/destinations/world-city.svg",
                "UNESCO 17th-century canal rings, cycling & Dutch Masters",
                "Picturesque gabled canal houses, Van Gogh Museum, Rijksmuseum, Anne Frank House, and Jordaan cafes.",
                "Amsterdam welcomes travelers at a gentle human pace—best explored by canal boat or along tree-lined cobblestone quays.",
                "Dutch Golden Age maritime capital with UNESCO-listed concentric canal ring.",
                "Rijksmuseum, Van Gogh Museum, Anne Frank House, Canal Ring Cruise, Jordaan",
                "April – May (Tulips) & September", "EUR", "EUR (€) – Euro",
                "Stroopwafels, Dutch Pancakes, Bitterballen, Gouda Cheese", "GVB trams, NS trains from Schiphol, and bicycles.",
                "Anne Frank House releases timed tickets strictly online weeks ahead—book early.",
                "Always watch for fast-moving bicycles when stepping onto bike lanes.", 16000, 42000, "Moderate"),

            // NORTH AMERICA
            WorldPlace("New York City – Manhattan Skyline", "new-york-usa", "USA", "New York, Arizona & Nevada", "New York", "modern-cities",
                40.7128, -74.0060, "/images/destinations/world-city.svg",
                "Statue of Liberty, Central Park, Times Square & Broadway",
                "Iconic global metropolis spanning Manhattan skyscrapers, world museums, Brooklyn Bridge, and diverse boroughs.",
                "New York City pulses with unmistakable energy—from Central Park's green sanctuary and Metropolitan Museum of Art to Times Square lights and Statue of Liberty ferries.",
                "Historic immigrant gateway and cultural capital of the United States.",
                "Statue of Liberty, Central Park, Empire State Building, Times Square, Brooklyn Bridge",
                "April – June & September – November", "USD", "USD ($) – US Dollar",
                "New York Pizza, Bagels, Cheesecake, Global Street Food", "24/7 NYC Subway with OMNY contactless tap-to-pay.",
                "Walk Brooklyn Bridge at sunrise from Brooklyn toward Manhattan for skyline views.",
                "Stick to official ferry ticket booths at Battery Park for Liberty Island.", 20000, 60000, "Luxury", featured: true),
            WorldPlace("Grand Canyon National Park", "grand-canyon-usa", "USA", "New York, Arizona & Nevada", "Grand Canyon Village", "adventure-tourism",
                36.1069, -112.1129, "/images/destinations/world-canyon.svg",
                "Mile-deep Colorado River gorge of layered red-rock geology",
                "South Rim panoramic overlooks, Bright Angel Trail, Desert View Watchtower, and golden canyon sunrises.",
                "Carved by the Colorado River over millions of years, the Grand Canyon reveals nearly two billion years of Earth's geological history across dramatic crimson cliffs.",
                "UNESCO World Heritage National Park preserving ancient ancestral Puebloan heritage.",
                "Mather Point, Bright Angel Trail, Hermit Road, Desert View Watchtower",
                "March – May & September – November", "USD", "USD ($) – US Dollar",
                "Southwestern grill & lodge dining inside Grand Canyon Village", "Free park shuttle buses along South Rim; road access from Flagstaff or Las Vegas.",
                "Book South Rim lodges or nearby Tusayan stays months in advance.",
                "Never attempt to hike to the river and back in a single hot summer day; carry electrolytes.", 15000, 40000, "Moderate", featured: true),
            WorldPlace("Las Vegas Strip & Red Rock", "las-vegas-usa", "USA", "New York, Arizona & Nevada", "Las Vegas", "modern-cities",
                36.1147, -115.1728, "/images/destinations/world-city.svg",
                "Entertainment capital of Neon Lights, shows & desert canyon gateways",
                "Dazzling resorts along Las Vegas Boulevard, Bellagio Fountains, Sphere, and nearby Hoover Dam & Red Rock Canyon.",
                "Rising dramatically in the Mojave Desert, Las Vegas combines world-class stage productions and themed resorts with easy day-trip access to Hoover Dam and Red Rock Canyon.",
                "Transformed from a desert railroad stop into a world-famous entertainment destination.",
                "Bellagio Fountains, Las Vegas Strip, Fremont Street, Red Rock Canyon, Hoover Dam",
                "March – May & October – November", "USD", "USD ($) – US Dollar",
                "World-class buffets, celebrity dining, classic American steakhouses", "RTC Deuce buses, Las Vegas Monorail, and rideshares.",
                "Walk between Strip resorts via air-conditioned skybridges and indoor walkways in summer.",
                "Hydrate frequently in dry Mojave desert air.", 16000, 48000, "Luxury"),
            WorldPlace("Toronto & Vancouver", "toronto-vancouver-canada", "CAN", "Ontario & British Columbia", "Toronto", "modern-cities",
                43.6532, -79.3832, "/images/destinations/world-swiss.svg",
                "CN Tower lakeside skyline & Pacific mountain-framed Vancouver",
                "Multicultural Canadian icons featuring CN Tower & Niagara proximity in Ontario alongside Stanley Park in BC.",
                "Canada's marquee cities deliver clean waterfront trails, multicultural neighborhoods, Stanley Park's rainforest seawall, and iconic harbor skylines.",
                "Vibrant multicultural hubs linking Great Lakes and Pacific Coast heritage.",
                "CN Tower, Toronto Islands, Niagara Falls Day Trip, Vancouver Stanley Park & Capilano",
                "June to September", "CAD", "CAD ($) – Canadian Dollar",
                "Poutine, Maple treats, Pacific Salmon, Global cuisines", "TTC subway/streetcars in Toronto; SkyTrain & SeaBus in Vancouver.",
                "Pair Toronto with a day trip to Niagara Falls and Vancouver with Whistler's Sea-to-Sky Highway.",
                "Pack layers for breezy waterfront evenings.", 16000, 42000, "Moderate"),
            WorldPlace("Cancun – Riviera Maya", "cancun-mexico", "MEX", "Quintana Roo", "Cancun", "beaches-islands",
                21.1619, -86.8515, "/images/destinations/india-beach.svg",
                "Turquoise Caribbean shores & gateway to Mayan pyramids",
                "Powdery white beaches of the Hotel Zone, Isla Mujeres ferries, freshwater cenotes, and Chichén Itzá excursions.",
                "Located along Mexico's Yucatán Peninsula, Cancun blends Caribbean coral reefs with ancient Mayan archaeological wonders and emerald jungle cenotes.",
                "Anchored near historic Mayan coastal settlements of Quintana Roo.",
                "Playa Delfines, Isla Mujeres, Cenotes Route, Chichén Itzá Day Excursion",
                "December to April", "MXN", "MXN ($) – Mexican Peso",
                "Tacos al Pastor, Cochinita Pibil, Ceviche, Agua Fresca", "ADO buses, R1/R2 Hotel Zone buses, and licensed excursion shuttles.",
                "Swim in biodegradable sunscreen to protect sensitive Caribbean coral and cenote ecosystems.",
                "Drink bottled or filtered water and use official airport shuttles.", 14000, 40000, "Moderate"),

            // SOUTH AMERICA
            WorldPlace("Rio de Janeiro", "rio-de-janeiro-brazil", "BRA", "Rio de Janeiro State", "Rio de Janeiro", "beaches-islands",
                -22.9068, -43.1729, "/images/destinations/world-coastal.svg",
                "Christ the Redeemer, Sugarloaf Mountain & Copacabana curves",
                "Dramatic granite peaks rising beside Atlantic beaches, Tijuca urban rainforest, and samba heritage.",
                "Few cities match Rio's natural drama—where lush rainforest ridges meet Copacabana and Ipanema sands beneath Corcovado's iconic statue.",
                "Former Brazilian capital celebrated globally for Carnival and modernist beach promenades.",
                "Christ the Redeemer (Corcovado), Sugarloaf Cable Car, Copacabana & Ipanema, Selarón Steps",
                "May to October", "BRL", "BRL (R$) – Brazilian Real",
                "Feijoada, Pão de Queijo, Açaí bowls, Churrasco", "MetrôRio, official Corcovado rack train, and Sugarloaf cableway.",
                "Take the first morning cog train up Corcovado for clear views and fewer crowds.",
                "Leave valuables at your hotel safe when visiting beaches.", 14000, 38000, "Moderate"),
            WorldPlace("Buenos Aires", "buenos-aires-argentina", "ARG", "Buenos Aires City", "Buenos Aires", "modern-cities",
                -34.6037, -58.3816, "/images/destinations/world-city.svg",
                "Paris of South America – tango boulevards, La Boca & Teatro Colón",
                "Grand European-style avenues, colorful Caminito street in La Boca, Recoleta architecture, and vibrant cafe culture.",
                "Argentina's capital blends ornate 19th-century theaters and literary bookstores like El Ateneo Grand Splendid with soulful tango plazas and leafy Palermo parks.",
                "Historic Río de la Plata port shaped by European immigration and Argentine tango culture.",
                "Caminito (La Boca), Teatro Colón, Recoleta, Plaza de Mayo, San Telmo Market",
                "March – May & September – November", "ARS", "ARS ($) – Argentine Peso",
                "Empanadas, Medialunas, Dulce de Leche, Argentine Asado", "Subte metro lines and SUBE transit card.",
                "Explore San Telmo's Sunday antique market along Defensa Street.",
                "Keep phones secure in busy transit hubs and check current currency exchange guidelines.", 12000, 34000, "Moderate"),
            WorldPlace("Machu Picchu", "machu-picchu-peru", "PER", "Cusco Region", "Machu Picchu", "historical-places",
                -13.1631, -72.5450, "/images/destinations/india-himalayas.svg",
                "15th-century Inca citadel perched high in Andean cloud forests",
                "UNESCO Wonder of the World featuring precision dry-stone terraces, Intihuatana stone, and Huayna Picchu views.",
                "High above the Urubamba River gorge at 2,430 meters, Machu Picchu stands as an astonishing feat of Inca astronomy, terrace engineering, and mountain harmony.",
                "Built c. 1450 CE under Inca Emperor Pachacuti and brought to global fame in 1911.",
                "Sacred Citadel Terraces, Temple of the Sun, Guardhouse Panorama, Aguas Calientes",
                "May to September (Dry season)", "PEN", "PEN (S/) – Peruvian Sol",
                "Ceviche, Lomo Saltado, Quinoa soups, Coca tea", "Scenic trains from Cusco/Ollantaytambo to Aguas Calientes, followed by shuttle bus.",
                "Official timed Machu Picchu circuit tickets sell out months ahead—book directly early.",
                "Acclimatize in the Sacred Valley/Cusco before ascending high trails.", 18000, 48000, "Luxury", featured: true),

            // AFRICA
            WorldPlace("Pyramids of Giza", "pyramids-of-giza-egypt", "EGY", "Giza Governorate", "Giza", "historical-places",
                29.9792, 31.1342, "/images/destinations/world-desert.svg",
                "Last surviving Wonder of the Ancient World & the Great Sphinx",
                "Monumental 4,500-year-old Great Pyramid of Khufu, Khafre, Menkaure, and the enigmatic Great Sphinx.",
                "Rising from the Giza Plateau on Cairo's edge, the Great Pyramids embody ancient Egyptian engineering mastery alongside the modern Grand Egyptian Museum nearby.",
                "Built during Egypt's Old Kingdom (c. 2580–2510 BCE) as royal pharaonic monuments.",
                "Great Pyramid of Khufu, Great Sphinx, Panorama Plateau, Grand Egyptian Museum",
                "October to April", "EGP", "EGP (£) – Egyptian Pound",
                "Koshari, Ful Medames, Ta'ameya, Mint Tea", "Official rideshares or guided private cars from central Cairo.",
                "Arrive right at opening time (typically morning) to beat midday desert heat and tour buses.",
                "Negotiate camel/horse rides only at official regulated stations or politely decline.", 10000, 28000, "Moderate", featured: true),
            WorldPlace("Cape Town – Table Mountain", "cape-town-south-africa", "ZAF", "Western Cape", "Cape Town", "wildlife-and-nature",
                -33.9249, 18.4241, "/images/destinations/world-coastal.svg",
                "Flat-topped Table Mountain, Cape Peninsula & Boulders penguins",
                "Aerial cableway above Table Bay, colorful Bo-Kaap houses, Kirstenbosch Gardens, and Cape Point.",
                "Cradled between two oceans and dramatic sandstone cliffs, Cape Town offers extraordinary coastal drives along Chapman's Peak and rich cultural history.",
                "Historic maritime station around the Cape of Good Hope.",
                "Table Mountain Cableway, V&A Waterfront, Boulders Beach Penguins, Cape Point, Bo-Kaap",
                "November to March", "ZAR", "ZAR (R) – South African Rand",
                "Cape Malay Curry, Bobotie, Gatsby sandwich, Rooibos tea", "MyCiTi buses, Hop-on Hop-off sightseeing buses, and rideshares.",
                "Ride the Table Mountain cable car on your very first clear wind-free day, as clouds can roll in.",
                "Stick to well-lit populated zones at night and hike only in groups.", 13000, 36000, "Moderate"),
            WorldPlace("Maasai Mara National Reserve", "maasai-mara-kenya", "KEN", "Narok County", "Maasai Mara", "wildlife-and-nature",
                -1.4061, 35.0168, "/images/destinations/bihar-wildlife.svg",
                "Iconic East African savannah & Great Migration wildlife safari",
                "Rolling golden grasslands teeming with lions, elephants, giraffes, cheetahs, and seasonal wildebeest crossings.",
                "Stretching across southwestern Kenya into Tanzania's Serengeti ecosystem, Maasai Mara is among Earth's most extraordinary wildlife sanctuaries.",
                "Protected reserve stewarded alongside local Maasai communities.",
                "Big Five Game Drives, Mara River Crossings, Hot Air Balloon Safaris, Maasai Cultural Visits",
                "July – October (Great Migration) & January – February", "KES", "KES – Kenyan Shilling",
                "Nyama Choma, Ugali, Sukuma Wiki, Kenyan Chai", "Safari 4x4 overland vehicles from Nairobi (5–6 hrs) or short bush flights.",
                "Bring binoculars, neutral-toned layers for chilly dawn drives, and a zoom camera lens.",
                "Follow park ranger guidance at all times during wildlife sightings.", 20000, 65000, "Luxury", trending: true),
            WorldPlace("Marrakech – Medina & Gardens", "marrakech-morocco", "MAR", "Marrakech-Safi", "Marrakech", "historical-places",
                31.6295, -7.9811, "/images/destinations/world-desert.svg",
                "Ochre-walled Red City of vibrant souks, riads & Atlas vistas",
                "Bustling Jemaa el-Fnaa square, Bahia Palace tilework, serene Majorelle Garden, and artisan spice alleys.",
                "Founded nearly a millennium ago at the foot of the High Atlas Mountains, Marrakech immerses travelers in courtyard riads, cedar woodcraft, and fragrant tagines.",
                "Historic Almoravid imperial city founded in 1070 CE.",
                "Jemaa el-Fnaa, Jardin Majorelle, Bahia Palace, Koutoubia Mosque Gardens, Ben Youssef Madrasa",
                "March – May & September – November", "MAD", "MAD – Moroccan Dirham",
                "Lamb/Vegetable Tagine, Couscous, Pastilla, Moroccan Mint Tea", "Walkable old Medina; petit taxis with meters outside Medina walls.",
                "Download offline maps before navigating the labyrinthine Medina souks.",
                "Agree on taxi fares or insist on the meter before starting rides.", 9000, 26000, "Moderate"),

            // OCEANIA
            WorldPlace("Sydney & Melbourne", "sydney-melbourne-australia", "AUS", "New South Wales & Victoria", "Sydney", "modern-cities",
                -33.8568, 151.2153, "/images/destinations/world-coastal.svg",
                "Harbour icons, Bondi coastal walks & Melbourne laneway coffee",
                "Sydney Opera House & Harbour Bridge paired with Melbourne's street-art laneways and Great Ocean Road.",
                "Australia's two iconic eastern cities contrast sunlit Pacific harbor ferries and surf beaches with Melbourne's renowned café culture and coastal limestone cliffs.",
                "Port Jackson maritime heritage alongside gold-rush Victorian architecture in Melbourne.",
                "Sydney Opera House, Harbour Bridge, Bondi–Coogee Walk, Melbourne Laneways & Great Ocean Road",
                "September – November & March – May", "AUD", "AUD ($) – Australian Dollar",
                "Flat White coffee, Meat Pies, Barramundi, Lamingtons", "Opal card ferries/trains in Sydney; Myki free CBD trams in Melbourne.",
                "Take the public Manly Ferry across Sydney Harbour at sunset for unforgettable Opera House views.",
                "Wear high-SPF sunscreen even on mild overcast Australian coastal days.", 18000, 52000, "Luxury", featured: true),
            WorldPlace("Queenstown – Alpine Adventure", "queenstown-new-zealand", "NZL", "Otago", "Queenstown", "adventure-tourism",
                -45.0312, 168.6626, "/images/destinations/world-swiss.svg",
                "Southern Hemisphere adventure capital on glacial Lake Wakatipu",
                "Remarkables mountain backdrop, Skyline Gondola, Milford Sound day tours, and world-famous alpine trails.",
                "Framed by jagged Remarkables peaks on the shores of Lake Wakatipu, Queenstown pairs adrenaline sports with serene fiordland landscapes.",
                "Historic Otago gold-rush town evolved into New Zealand's premier alpine resort.",
                "Lake Wakatipu, Skyline Gondola & Luge, Glenorchy Drive, Milford Sound Excursions",
                "December – February & June – August (Skiing)", "NZD", "NZD ($) – New Zealand Dollar",
                "New Zealand Lamb, Fergburger, Hokey Pokey Ice Cream", "Orbus local buses, Queenstown Airport shuttles, and scenic coach tours.",
                "Book Milford Sound coach-cruise combos early in summer as highway capacity fills.",
                "Weather shifts rapidly in alpine Otago—carry waterproof layers.", 18000, 50000, "Luxury")
        ];
    }

    private static List<Attraction> BuildAttractions(Dictionary<string, TouristPlace> p)
    {
        var list = new List<Attraction>();
        void AddAttr(string slug, string name, string type, string desc, string best)
        {
            if (p.TryGetValue(slug, out var place))
            {
                list.Add(new Attraction
                {
                    TouristPlaceId = place.Id,
                    Name = name,
                    Type = type,
                    Description = desc,
                    BestTime = best,
                    ImageUrl = place.MainImageUrl
                });
            }
        }

        AddAttr("mahabodhi-temple-bodh-gaya", "Sacred Bodhi Tree & Vajrasana", "Spiritual Landmark", "Descendant of the original Peepal tree under which Siddhartha Gautama attained Enlightenment.", "Early morning meditation");
        AddAttr("mahabodhi-temple-bodh-gaya", "Great Buddha Statue (80 ft)", "Monument", "Iconic sandstone and granite seated Buddha statue surrounded by Japanese and Tibetan monasteries.", "Late afternoon");
        AddAttr("nalanda-university-ruins", "Great Stupa of Sariputta", "Archaeological Monument", "Stepped brick pyramid structure preserving stucco Buddha niches and staircase terraces.", "Morning");
        AddAttr("nalanda-university-ruins", "Nalanda Archaeological Museum", "Museum", "Houses bronze sculptures, seals, and stone inscriptions excavated from the ancient Mahavihara.", "Midday (check ASI closing day)");
        AddAttr("rajgir-glass-bridge", "Rajgir Skywalk Glass Bridge", "Adventure", "Transparent glass-floor cantilevered bridge suspended over the scenic forested gorge.", "Morning slot");
        AddAttr("taj-mahal-agra", "Charbagh Gardens & Reflecting Pool", "Architectural Garden", "Symmetrical Mughal garden framing the iconic marble dome.", "Sunrise");
        AddAttr("jaipur", "Amber Fort (Amer)", "Hill Fort", "Grand Rajput sandstone-and-marble palace complex overlooking Maota Lake.", "Morning");
        AddAttr("paris-france", "Louvre Museum", "Museum", "World's largest art museum housing the Mona Lisa and Winged Victory.", "Wednesday/Friday late hours");
        AddAttr("tokyo-japan", "Senso-ji Temple, Asakusa", "Historic Temple", "Tokyo's oldest Buddhist temple approached via lively Nakamise shopping street.", "Early morning");
        AddAttr("interlaken-zurich-switzerland", "Jungfraujoch Railway Excursion", "Alpine Peak", "High-altitude cogwheel train journey to Europe's highest railway station.", "Clear morning");
        return list;
    }

    private static List<Hotel> BuildHotels(Dictionary<string, TouristPlace> p)
    {
        var list = new List<Hotel>();
        void AddHotel(string slug, string name, int stars, string address, string price, string currency, string amenities, string booking)
        {
            if (p.TryGetValue(slug, out var place))
            {
                list.Add(new Hotel
                {
                    TouristPlaceId = place.Id,
                    Name = name,
                    StarRating = stars,
                    Address = address,
                    PriceRange = price,
                    CurrencyCode = currency,
                    Amenities = amenities,
                    BookingInfo = booking,
                    ImageUrl = "/images/destinations/hotel-stay.svg"
                });
            }
        }

        AddHotel("mahabodhi-temple-bodh-gaya", "Hotel Siddhartha Vihara (BSTDC)", 3, "Near Mahabodhi Temple Road, Bodh Gaya, Bihar", "₹2,200 – ₹4,500 / night (approx.)", "INR", "Wi-Fi, Vegetarian Dining, Parking, AC Rooms", "Bihar State Tourism (BSTDC) & major travel portals");
        AddHotel("mahabodhi-temple-bodh-gaya", "Marasa Sarovar Premiere", 5, "Mathey Pur, Bodh Gaya, Bihar", "₹7,500 – ₹14,000 / night (approx.)", "INR", "Pool, Spa, Multi-cuisine Restaurant, Airport Transfer", "Direct hotel website & hospitality portals");
        AddHotel("rajgir-hills", "Hotel Gautam Vihar (BSTDC)", 3, "Station Road, Rajgir, Nalanda, Bihar", "₹1,800 – ₹3,800 / night (approx.)", "INR", "Parking, Dining Hall, Garden Lawn, AC Rooms", "BSTDC reservation portal");
        AddHotel("bihar-museum-patna", "Hotel Maurya Patna", 5, "Fraser Road, South Gandhi Maidan, Patna, Bihar", "₹6,500 – ₹12,500 / night (approx.)", "INR", "Pool, Fine Dining, Fitness Center, Business Lounge", "Direct hotel reservation");
        AddHotel("valmiki-tiger-reserve", "Valmiki Vihar Eco-Cottages (BSTDC)", 3, "Valmiki Nagar, West Champaran, Bihar", "₹2,000 – ₹4,200 / night (approx.)", "INR", "Forest Edge Cottages, Guided Safari Desk, Dining", "Bihar Eco-Tourism / BSTDC");
        AddHotel("taj-mahal-agra", "Taj Hotel & Convention Centre Agra", 5, "Taj East Gate Road, Agra, Uttar Pradesh", "₹8,000 – ₹16,000 / night (approx.)", "INR", "Rooftop Infinity Pool, Spa, Dining", "IHCL / Taj Hotels portal");
        AddHotel("jaipur", "Rambagh & Heritage Haveli Stays", 4, "Bani Park / Civil Lines, Jaipur, Rajasthan", "₹4,500 – ₹18,000 / night (approx.)", "INR", "Courtyard Pool, Heritage Architecture, Wi-Fi", "Major booking platforms");
        AddHotel("paris-france", "Left Bank Boutique Hotel Stays", 4, "Saint-Germain-des-Prés / 7th Arr., Paris", "€180 – €350 / night (approx.)", "EUR", "Wi-Fi, Breakfast Café, Metro Access", "Check verified hospitality portals");
        AddHotel("tokyo-japan", "Shinjuku & Asakusa City Hotels", 4, "Shinjuku / Taito Ward, Tokyo", "¥16,000 – ¥35,000 / night (approx.)", "JPY", "JR Station Proximity, Wi-Fi, Concierge", "Check verified hospitality portals");
        return list;
    }

    private static List<Review> BuildReviews(Dictionary<string, TouristPlace> p, string userId, string adminId)
    {
        var list = new List<Review>();
        void AddRev(string slug, string uid, int rating, string title, string comment, int daysAgo)
        {
            if (p.TryGetValue(slug, out var place))
            {
                list.Add(new Review
                {
                    TouristPlaceId = place.Id,
                    UserId = uid,
                    Rating = rating,
                    Title = title,
                    Comment = comment,
                    VisitDate = DateTime.UtcNow.AddDays(-daysAgo - 10),
                    IsApproved = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-daysAgo)
                });
            }
        }

        AddRev("mahabodhi-temple-bodh-gaya", userId, 5, "Deeply peaceful spiritual atmosphere", "Sitting beneath the Bodhi Tree at dawn while monks chant is unforgettable. Easy access from Gaya Airport and well-organized temple grounds.", 12);
        AddRev("nalanda-university-ruins", userId, 5, "Awe-inspiring ancient university campus", "Walking through the 5th-century brick monasteries gives chills. Don't skip the nearby Nalanda Museum and Silao Khaja stalls!", 9);
        AddRev("rajgir-glass-bridge", userId, 5, "Thrilling skywalk and lush Rajgir valley", "Book online tickets early in the morning—the glass skywalk and suspension bridge over the forest hills are fantastic.", 6);
        AddRev("bihar-museum-patna", adminId, 5, "World-class curation in Patna", "The Didarganj Yakshi gallery and interactive Bihar history wings rival top international museums.", 15);
        AddRev("taj-mahal-agra", userId, 5, "Breathtaking at sunrise", "Arrived at East Gate at 6 AM—the marble glow at dawn is surreal.", 20);
        AddRev("munnar", userId, 5, "Emerald tea hills and cool mist", "Eravikulam National Park and morning mist over the tea slopes made our Kerala trip unforgettable.", 18);
        AddRev("paris-france", adminId, 5, "Timeless art and riverside walks", "Book Louvre timed tickets ahead and stroll along the Seine at dusk.", 25);
        AddRev("tokyo-japan", userId, 5, "Spotless transit and incredible food", "From Asakusa shrines to Shibuya lights, every train ran to the second.", 14);
        return list;
    }
}
