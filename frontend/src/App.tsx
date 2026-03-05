import { useEffect, useState } from "react";
import { getCountries, getCountryByCode, type Country } from "./api/countries";
import WorldMap from "./components/WorldMap";
import { ApiError } from "./api/client";

export default function App() {
    const [countries, setCountries] = useState<Country[]>([]);
    const [error, setError] = useState("");
    //country lookup refs
    const [searchCode, setSearchCode] = useState("");
    const [selectedCountry, setSelectedCountry] = useState<Country | null>(null);
    //map refs
    const [selectedCode, setSelectedCode] = useState<string>("");

    useEffect(() => {
        getCountries()
            .then(setCountries)
            .catch((e) => setError(String(e)));
    }, []);

    // country lookup function from input box
    async function handleLookup() {
        try {
            const result = await getCountryByCode(searchCode);
            setSelectedCountry(result);
        } catch (err) {
            setError(String(err));
        }
    }
    // country lookup from map click event
    async function handleMapSelect(code: string) {
        setSearchCode(code);
        setSelectedCode(code);
        try {
            const result = await getCountryByCode(code);
            setSelectedCountry(result);
            setError("");
        } catch (err) {
            setSelectedCountry(null);
            if (err instanceof ApiError && err.status === 404) {
                setError('Ah dang. No data in the database for "${code}" yet.');
            } else {
                setError(String(err));
            }
            
        }
    }

    return (
        <div style={{ padding: 24, fontFamily: "system-ui, sans-serif" }}>
            <h1>D424 Capstone</h1>
            <div style={{ marginBottom: 20 }}>
                <h2>Interactive Map</h2>
                <WorldMap
                    selectedCode={selectedCode}
                    onSelectCode={handleMapSelect}
                />

                <h2>Country Lookup</h2>
                <input
                    type="text"
                    placeholder="Enter country code (US)"
                    value={searchCode}
                    onChange={(e) => setSearchCode(e.target.value)}
                />
                <button onClick={handleLookup} style={{ marginLeft: 10 }}>
                    Lookup
                </button>

                {selectedCountry && (
                    <div style={{ marginTop: 10 }}>
                        <strong>{selectedCountry.name}</strong><br />
                        Region: {selectedCountry.region}<br />
                        Population: {selectedCountry.population.toLocaleString()}<br />
                        GDP: ${selectedCountry.gdp.toLocaleString()}
                    </div>
                )}
            </div>
            {error && (
                <pre style={{ color: "crimson", whiteSpace: "pre-wrap" }}>{error}</pre>
            )}

            <h2>Countries</h2>
            <ul>
                {countries.map((c) => (
                    <li key={c.id}>
                        {c.name} ({c.code}) — {c.region}
                    </li>
                ))}
            </ul>
        </div>
    );
}