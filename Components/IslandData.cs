namespace DiscoverBahamas.Components;

public class IslandData
{
    public static List<Island> Islands = new()
    {
        new Island()
        {
            Name = "Grand Bahama",
            Slug = "GrandBahama",
            Description = "Home to Freeport, beaches and national parks.",
            Image = "/images/freeport.jpeg",
            Region = "Northern Bahamas",
            Capital = "West End",
            Text = """
                <p>Grand Bahama combines an urban centre with pine forests, coastal habitats and cave systems. Freeport is a major commercial and tourism centre.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island lies in the northwestern Bahamas. Freeport, West End and Eight Mile Rock are important communities.</p>
                """,
            Attractions = new string[3]
            {
                "Lucayan National Park",
                "Gold Rock Beach",
                "Peterson Cay National Park",
            }
        },
        new Island()
        {
            Name = "New Providence",
            Slug = "NewProvidence",
            Description = "Home to Nassau, the capital of The Bahamas.",
            Image = "/images/Nassau.jpg",
            Region = "Northern Bahamas",
            Text = """
                <p>New Providence is the centre of Bahamian government and a major hub for business and tourism. Historic buildings, local markets, Bahamian food and Junkanoo reflect the island’s cultural heritage.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island lies near the centre of the northern Bahamian island group. Nassau occupies much of the island; Adelaide and Gambier are historic communities.</p>
                """,
            Attractions = new string[3]
            {
                "Queen’s Staircase",
                "Fort Fincastle",
                "National Art Gallery of The Bahamas",
            }
        },
        new Island()
        {
            Name = "Abaco",
            Slug = "Abaco",
            Description = "An island chain known for boating and historic settlements.",
            Image = "/images/Abaco.jpg",
            Region = "Northern Bahamas",
            Text = """
                <p>The Abacos are popular for sailing, fishing and exploring small harbour communities. Traditional boatbuilding is part of the local heritage.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>Great Abaco and Little Abaco are accompanied by numerous offshore cays. Marsh Harbour, Sandy Point and Hope Town are key settlements in the island group.</p>
                """,
            Attractions = new string[3]
            {
                "Elbow Reef Lighthouse",
                "Tahiti Beach",
                "Man-O-War Cay",
            }
        },
        new Island()
        {
            Name = "Eleuthera",
            Slug = "eleuthera",
            Description = "A narrow island known for the Glass Window Bridge.",
            Image = "/images/Eleuthera.webp",
            Region = "Northern Bahamas",
            Text = """
                <p>Eleuthera is known for pineapple farming, quiet beaches and dramatic coastal scenery. Its Atlantic shore contrasts with the calmer waters on the western side.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The long, narrow island extends through the northeastern Bahamas. Governor’s Harbour, Rock Sound and Gregory Town are important settlements.</p>
                """,
            Attractions = new string[3]
            {
                "Glass Window Bridge",
                "Pineapple fields near Gregory Town",
                "Ocean Hole at Rock Sound",
            }
        },
        new Island()
        {
            Name = "Cat Island",
            Slug = "catisland",
            Description = "Home to Mount Alvernia, the highest point in The Bahamas.",
            Image = "/images/catisland.avif",
            Region = "Central Bahamas",
            Text = """
                <p>Cat Island offers a quieter experience of Bahamian rural life. Local traditions, fishing and historic buildings are important parts of the island’s identity.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island has rolling limestone hills and coastal beaches. Arthur’s Town, New Bight and Port Howe are among its settlements.</p>
                """,
            Attractions = new string[3]
            {
                "Mount Alvernia and the Hermitage",
                "Old Bight Beach",
                "Sir Sidney Poitier’s boyhood home",
            }
        },
        new Island()
        {
            Name = "Long Island",
            Slug = "longisland",
            Description = "Known for Dean’s Blue Hole and scenic coastlines.",
            Image = "/images/LongIsland.jpg",
            Region = "Central Bahamas",
            Text = """
                <p>Long Island has a strong fishing heritage and is known for its natural swimming and diving sites. Limestone caves and historic churches add to its cultural and natural attractions.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island is long and narrow, with Atlantic cliffs and sheltered western shallows. Clarence Town, Deadman’s Cay and Stella Maris are key communities.</p>
                """,
            Attractions = new string[3]
            {
                "Dean’s Blue Hole",
                "Hamilton’s Cave",
                "Cape Santa Maria Beach",
            }
        },
        new Island()
        {
            Name = "Andros",
            Slug = "andros",
            Description = "The largest Bahamian island group, known for blue holes and reefs.",
            Image = "/images/Andros.jpg",
            Region = "Central Bahamas",
            Text = """
                <p>Andros is a major destination for nature lovers and anglers. Its forests, wetlands and offshore reef support diverse wildlife, while local artisans produce colourful batik fabrics.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island group is divided by tidal channels. Nicholls Town, Fresh Creek, Moxey Town and Congo Town are important settlements.</p>
                """,
            Attractions = new string[3]
            {
                "Blue Holes National Park",
                "Andros Barrier Reef",
                "Androsia Batik Factory",
            }
        },
        new Island()
        {
            Name = "Exuma",
            Slug = "exuma",
            Description = "Known for turquoise waters, sandbars and the swimming pigs.",
            Image = "/images/Exuma.jpg",
            Region = "Central Bahamas",
            Text = """
                <p>The Exumas are a chain of islands and cays with shallow clear waters and protected marine habitats. Boating and snorkelling are popular ways to experience the area.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>Great Exuma, Little Exuma and the Exuma Cays extend through the central Bahamas. George Town, Rolleville and Staniel Cay are notable communities.</p>
                """,
            Attractions = new string[3]
            {
                "Big Major Cay (Pig Beach)",
                "Thunderball Grotto",
                "Exuma Cays Land and Sea Park",
            }
        },
        new Island()
        {
            Name = "Bimini",
            Slug = "bimini",
            Description = "Known for fishing, beaches and proximity to Florida.",
            Image = "/images/Bimini.webp",
            Region = "Northern Bahamas",
            Text = """
                <p>Bimini has a long connection with sport fishing and maritime travel. Its marine environment and local history draw visitors interested in both nature and culture.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>North and South Bimini lie in the western Bahamas near the Florida coast. Alice Town and Bailey Town are communities on North Bimini.</p>
                """,
            Attractions = new string[3]
            {
                "Dolphin House Museum",
                "SS Sapona Shipwreck",
                "Bimini Road",
            }
        },
        new Island()
        {
            Name = "Berry Islands",
            Slug = "berryislands",
            Description = "A group of cays known for boating and fishing.",
            Image = "/images/berryIslands.jpg",
            Region = "Northern Bahamas",
            Text = """
                <p>The Berry Islands offer sandy shores, marine habitats and access to deep-water fishing. Many of the small cays are uninhabited.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The group lies near the Tongue of the Ocean. Bullocks Harbour on Great Harbour Cay is a main settlement, and Chub Cay is another important destination.</p>
                """,
            Attractions = new string[3]
            {
                "Sugar Beach",
                "Hoffman’s Cay Blue Hole",
                "Chub Cay",
            }
        },
        new Island()
        {
            Name = "San Salvador",
            Slug = "san-salvador",
            Description = "Known for historic landmarks, lakes and beaches.",
            Image = "/images/SanSalvador.jpg",
            Region = "Southern Bahamas",
            Text = """
                <p>San Salvador is associated with the 1492 voyage of Christopher Columbus, although the precise first landing site remains debated. The island also offers opportunities for diving and nature exploration.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island has inland lakes, coastal reefs and low limestone terrain. Cockburn Town and United Estates are key settlements.</p>
                """,
            Attractions = new string[3]
            {
                "Great Lake National Park",
                "Watling’s Blue Hole",
                "Bonefish Bay Beach",
            }
        },
        new Island()
        {
            Name = "Rum Cay",
            Slug = "rumcay",
            Description = "A quiet island known for coral reefs and maritime history.",
            Image = "/images/RumCay.jpg",
            Region = "Southern Bahamas",
            Text = """
                <p>Rum Cay has a history connected to salt production and seafaring. Visitors can discover coastal scenery, ancient rock art and offshore dive sites.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>Rum Cay is a small island in the southeastern Bahamas, with beaches, limestone terrain and a salt pond. Port Nelson is its main settlement.</p>
                """,
            Attractions = new string[3]
            {
                "Hartford Cave",
                "Rum Cay Salt Pond",
                "HMS Conqueror Shipwreck",
            }
        },
        new Island()
        {
            Name = "Inagua",
            Slug = "ingua",
            Description = "Known for flamingos, salt production and protected wildlife.",
            Image = "/images/inagua.jpg",
            Region = "Southern Bahamas",
            Text = """
                <p>Inagua is important for bird conservation and commercial salt production. Its wetlands attract flamingos and other birds, making it a notable nature destination.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>Great Inagua and Little Inagua lie in the southern Bahamas. Matthew Town is the principal settlement on Great Inagua.</p>
                """,
            Attractions = new string[3]
            {
                "Inagua National Park",
                "Great Inagua Lighthouse",
                "The Salt House",
            }
        },
        new Island()
        {
            Name = "Mayaguana",
            Slug = "mayaguana",
            Description = "A remote island with peaceful beaches and natural habitats.",
            Image = "/images/Mayaguana.jpg",
            Region = "Southern Bahamas",
            Text = """
                <p>Mayaguana offers an experience of small island communities, fishing and outdoor exploration. Its secluded coastline is suited to visitors interested in nature.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island lies in the southeastern Bahamas. Abraham’s Bay, Betsy Bay and Pirate’s Well are its principal settlements.</p>
                """,
            Attractions = new string[3]
            {
                "Booby Cay",
                "Abraham’s Bay Town Square",
                "Pirate’s Well",
            }
        },
        new Island()
        {
            Name = "Acklins",
            Slug = "acklins",
            Description = "Known for shallow fishing flats and quiet communities.",
            Image = "/images/Acklins.jpg",
            Region = "Southern Bahamas",
            Text = """
                <p>Acklins has a rich heritage, including evidence of early Lucayan settlement. Its shallow waters attract bonefish and its rural coastline provides opportunities to explore nature.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island borders the Bight of Acklins. Spring Point, Lovely Bay and Mason’s Bay are key settlements.</p>
                """,
            Attractions = new string[3]
            {
                "Pompey Bay Beach and Lucayan sites",
                "Bight of Acklins fishing flats",
                "Spring Point and Outside Kitchen ruins",
            }
        },
        new Island()
        {
            Name = "Crooked Island",
            Slug = "crookedisland",
            Description = "Known for historic settlements, caves and fishing.",
            Image = "/images/CrookedIsland.jpg",
            Region = "Southern Bahamas",
            Text = """
                <p>Crooked Island has a maritime history and a quiet rural landscape. Its caves and coastal sites offer opportunities to learn about the island’s past and natural environment.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island lies along the northern side of the Bight of Acklins. Colonel Hill and Landrail Point are notable settlements.</p>
                """,
            Attractions = new string[3]
            {
                "Bird Rock Lighthouse",
                "Marine Farm National Park",
                "Caves of Crooked Island",
            }
        },
        new Island()
        {
            Name = "Ragged Island",
            Slug = "raggedisland",
            Description = "A remote island known for fishing and salt-making heritage.",
            Image = "/images/RaggedIsland.jpg",
            Region = "Southern Bahamas",
            Text = """
                <p>Ragged Island has a maritime tradition and a history of producing salt. The surrounding waters and cays are known for fishing and remote coastal scenery.</p>
                <h3>Geography &amp; key settlements</h3>
                <p>The island lies at the southern end of the Ragged Island chain. Duncan Town is its main settlement.</p>
                """,
            Attractions = new string[3]
            {
                "Ragged Island Salt Ponds",
                "Duncan Town",
                "Hog Cay",
            }
        },
    };
}
