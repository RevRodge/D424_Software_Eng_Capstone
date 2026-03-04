import { useEffect, useState } from "react";
import { getCountries, type Country } from "./api/countries";

export default function App() {
    const [countries, setCountries] = useState<Country[]>([]);
    const [error, setError] = useState("");

    useEffect(() => {
        getCountries()
            .then(setCountries)
            .catch((e) => setError(String(e)));
    }, []);

    return (
        <div style={{ padding: 24, fontFamily: "system-ui, sans-serif" }}>
            <h1>D424 Capstone</h1>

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